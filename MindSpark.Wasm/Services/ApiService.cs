using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using MindSpark.Shared.Models;

namespace MindSpark.Wasm.Services;

public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
    public string? TeacherType { get; set; }
    public string? Grade { get; set; }
    public int Points { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AuthResult
{
    public string Token { get; set; } = "";
    public UserDto User { get; set; } = null!;
}

public class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class RegisterRequest
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "Student";
    public string? TeacherType { get; set; }
}

public class ApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private readonly AuthenticationStateProvider _authState;

    public ApiService(HttpClient http, IJSRuntime js, AuthenticationStateProvider authState)
    {
        _http = http;
        _js = js;
        _authState = authState;
    }

    private async Task<string?> GetTokenAsync()
    {
        try { return await _js.InvokeAsync<string>("localStorage.getItem", "authToken"); }
        catch { return null; }
    }

    private async Task SetTokenAsync(string token)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", "authToken", token);
    }

    public async Task RemoveTokenAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string url, object? body = null)
    {
        var token = await GetTokenAsync();
        var request = new HttpRequestMessage(method, url);
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body != null)
            request.Content = JsonContent.Create(body);
        return request;
    }

    private async Task<T> SendAsync<T>(HttpRequestMessage request)
    {
        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error ?? "Request failed");
        }
        var result = await response.Content.ReadFromJsonAsync<T>(JsonDefaults.Options);
        return result ?? throw new Exception("Null response");
    }

    private async Task SendAsync(HttpRequestMessage request)
    {
        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error ?? "Request failed");
        }
    }

    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, "api/auth/login", new LoginRequest { Username = username, Password = password });
        var result = await SendAsync<AuthResult>(request);
        await SetTokenAsync(result.Token);
        ((AuthStateProvider)_authState).NotifyUserAuthentication(result.Token);
        return result;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest model)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, "api/auth/register", model);
        var result = await SendAsync<AuthResult>(request);
        await SetTokenAsync(result.Token);
        ((AuthStateProvider)_authState).NotifyUserAuthentication(result.Token);
        return result;
    }

    public async Task LogoutAsync()
    {
        await RemoveTokenAsync();
        ((AuthStateProvider)_authState).NotifyUserLogout();
    }

    public async Task<UserDto> GetCurrentUserAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "api/auth/me");
        return await SendAsync<UserDto>(request);
    }

    public async Task<List<Assembly>> GetAssembliesAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "api/assemblies");
        return await SendAsync<List<Assembly>>(request);
    }

    public async Task<Assembly> GetAssemblyAsync(int id)
    {
        var request = await CreateRequestAsync(HttpMethod.Get, $"api/assemblies/{id}");
        return await SendAsync<Assembly>(request);
    }

    public async Task<Assembly> CreateAssemblyAsync(Assembly assembly)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, "api/assemblies", assembly);
        return await SendAsync<Assembly>(request);
    }

    public async Task UpdateAssemblyAsync(Assembly assembly)
    {
        var request = await CreateRequestAsync(HttpMethod.Put, $"api/assemblies/{assembly.Id}", assembly);
        await SendAsync(request);
    }

    public async Task DeleteAssemblyAsync(int id)
    {
        var request = await CreateRequestAsync(HttpMethod.Delete, $"api/assemblies/{id}");
        await SendAsync(request);
    }

    public async Task<List<AssemblySlot>> GetSlotsAsync(int assemblyId)
    {
        var request = await CreateRequestAsync(HttpMethod.Get, $"api/assemblies/{assemblyId}/slots");
        return await SendAsync<List<AssemblySlot>>(request);
    }

    public async Task<AssemblySlot> CreateSlotAsync(AssemblySlot slot)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, "api/slots", slot);
        return await SendAsync<AssemblySlot>(request);
    }

    public async Task UpdateSlotAsync(AssemblySlot slot)
    {
        var request = await CreateRequestAsync(HttpMethod.Put, $"api/slots/{slot.Id}", slot);
        await SendAsync(request);
    }

    public async Task DeleteSlotAsync(int id)
    {
        var request = await CreateRequestAsync(HttpMethod.Delete, $"api/slots/{id}");
        await SendAsync(request);
    }

    public async Task<AssemblySlot> ClaimSlotAsync(int slotId)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, $"api/slots/{slotId}/claim");
        return await SendAsync<AssemblySlot>(request);
    }

    public async Task<AssemblySlot> AutoFillSlotAsync(int slotId)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, $"api/slots/{slotId}/autofill");
        return await SendAsync<AssemblySlot>(request);
    }

    public async Task<List<ContentSubmission>> GetSubmissionsAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "api/submissions");
        return await SendAsync<List<ContentSubmission>>(request);
    }

    public async Task<ContentSubmission> CreateSubmissionAsync(ContentSubmission submission)
    {
        var request = await CreateRequestAsync(HttpMethod.Post, "api/submissions", submission);
        return await SendAsync<ContentSubmission>(request);
    }

    public async Task ReviewSubmissionAsync(int id, string status)
    {
        var request = await CreateRequestAsync(HttpMethod.Put, $"api/submissions/{id}/review", new { status });
        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error ?? "Review failed");
        }
    }

    public async Task<List<ContentLibraryItem>> GetLibraryAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "api/library");
        return await SendAsync<List<ContentLibraryItem>>(request);
    }

    public async Task<List<Badge>> GetBadgesAsync()
    {
        var request = await CreateRequestAsync(HttpMethod.Get, "api/badges");
        return await SendAsync<List<Badge>>(request);
    }

    public async Task<string> LookupWordAsync(string word)
    {
        var request = await CreateRequestAsync(HttpMethod.Get, $"api/dictionary/{Uri.EscapeDataString(word)}");
        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            throw new Exception("Word not found");
        return await response.Content.ReadAsStringAsync();
    }
}

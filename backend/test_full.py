from fastapi.testclient import TestClient
from app.main import app

c = TestClient(app)
r = c.post('/auth/login', json={'username': 'admin', 'password': 'admin123'})
h = {'Authorization': f'Bearer {r.json()["access_token"]}'}
r = c.post('/assemblies/', json={'title': 'Test', 'assembly_date': '2026-07-14', 'start_time': '08:00'}, headers=h)
print('Assembly:', r.status_code, r.json()['id'])
r = c.post('/assemblies/1/slots', json={'slot_type': 'word_of_day', 'title': 'Word', 'order': 1, 'duration_minutes': 3}, headers=h)
print('Slot:', r.status_code, r.json()['id'])
r = c.post('/assemblies/slots/1/claim', headers=h)
print('Claim:', r.status_code, r.json()['status'])
r = c.post('/content/', json={'slot_type': 'word_of_day', 'title': 'Ephemeral', 'body': 'Short-lived', 'slot_id': 1}, headers=h)
print('Submit:', r.status_code, r.text[:300])
if r.status_code == 200:
    r = c.put('/content/1/review', json={'status': 'approved'}, headers=h)
    print('Review:', r.status_code, r.json()['status'])
    r = c.get('/assemblies/1', headers=h)
    for s in r.json()['slots']:
        print(f"  Slot {s['order']}: {s['title']} [{s['status']}] content_id={s['content_id']}")

import requests

base = 'http://localhost:8000'
r = requests.post(f'{base}/auth/login', json={'username': 'admin', 'password': 'admin123'})
t = r.json()['access_token']
h = {'Authorization': f'Bearer {t}'}
print('Login:', r.status_code)

r = requests.post(f'{base}/assemblies/', json={'title': 'Monday Assembly', 'assembly_date': '2026-07-14', 'start_time': '08:00'}, headers=h)
print('Create assembly:', r.status_code, r.json())
aid = r.json()['id']

for typ, title, ord_ in [('word_of_day', 'Word of the Day', 1), ('idiom', 'Idiom of the Day', 2), ('thought', 'Thought for the Day', 3), ('announcement', 'Announcements', 4)]:
    r = requests.post(f'{base}/assemblies/{aid}/slots', json={'slot_type': typ, 'title': title, 'order': ord_, 'duration_minutes': 3}, headers=h)
    print(f'  Slot {ord_}: id={r.json()["id"]} status={r.json()["status"]}')

r = requests.post(f'{base}/assemblies/slots/1/claim', headers=h)
print('Claim slot 1:', r.status_code, r.json()['status'])

r = requests.post(f'{base}/assemblies/slots/4/auto-fill', headers=h)
print('Auto-fill slot 4:', r.status_code, r.json()['auto_fill_content'][:60])

r = requests.post(f'{base}/content/', json={'slot_type': 'word_of_day', 'title': 'Ephemeral', 'body': 'Lasting for a short time', 'slot_id': 1}, headers=h)
print('Submit content:', r.status_code, r.json()['id'], r.json()['status'])

r = requests.put(f'{base}/content/1/review', json={'status': 'approved'}, headers=h)
print('Review:', r.status_code, r.json()['status'])

r = requests.get(f'{base}/assemblies/{aid}', headers=h)
print('Assembly slots:')
for s in r.json()['slots']:
    print(f"  Slot {s['order']}: {s['title']} [{s['status']}]")

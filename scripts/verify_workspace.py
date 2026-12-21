"""End-to-end API checks. Writes only to the explicitly supplied disposable server."""
import concurrent.futures, csv, http.cookiejar, io, json, sys, urllib.request, urllib.error, uuid, zipfile
base=sys.argv[1] if len(sys.argv)>1 else 'http://127.0.0.1:5190'
if not base.startswith(('http://127.0.0.1:', 'http://localhost:')):raise SystemExit('Use a disposable loopback server.')
checks=[];suffix=uuid.uuid4().hex[:10]
class Client:
 def __init__(self):self.c=urllib.request.build_opener(urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()));self.token=None;self.session()
 def call(self,path,body=None,method=None,raw=None,content=None,csrf=True):
  headers={}
  if raw is not None:payload=raw;headers['Content-Type']=content
  elif body is not None:payload=json.dumps(body).encode();headers['Content-Type']='application/json'
  else:payload=None
  actual=method or ('POST' if payload is not None else 'GET')
  if csrf and actual not in ('GET','HEAD') and self.token:headers['X-CSRF-TOKEN']=self.token
  try:r=self.c.open(urllib.request.Request(base+path,data=payload,headers=headers,method=actual))
  except urllib.error.HTTPError as e:r=e
  with r:
   data=r.read();mime=r.headers.get('Content-Type','');value=json.loads(data) if 'application/json' in mime and data else data
   return r.status,value,dict(r.headers)
 def session(self):
  status,s,_=self.call('/api/session');assert status==200;(setattr(self,'token',s['csrfToken']));return s
 def upload(self,name,content):
  boundary='starlink'+uuid.uuid4().hex;data=(f'--{boundary}\r\nContent-Disposition: form-data; name="file"; filename="{name}"\r\nContent-Type: application/octet-stream\r\n\r\n').encode()+content+f'\r\n--{boundary}--\r\n'.encode()
  return self.call('/api/files',raw=data,content='multipart/form-data; boundary='+boundary)
def check(label,condition):
 if not condition:raise AssertionError(label)
 checks.append({'check':label,'result':'PASS'})
def status(client,path,body,expected,method=None):
 code,value,_=client.call(path,body,method);assert code==expected,(path,code,value);return value
guest=Client();a=Client();b=Client();admin=Client()
check('health uses SQLite',guest.call('/api/health')[1]['storage']=='SQLite')
check('anonymous workspace readable',guest.call('/api/data')[0]==200)
check('CSRF rejects forged write',guest.call('/api/auth/login',{'email':'x','password':'x'},csrf=False)[0]==400)
check('anonymous resource write denied',guest.call('/api/resources',{'title':'Forbidden'})[0]==401)
check('anonymous admin access denied',guest.call('/api/admin/summary')[0]==401)
pwd='IntegrationOnly!42-Teacher'
for client,label in [(a,'a'),(b,'b')]:
 result=status(client,'/api/auth/register',{'email':f'{label}-{suffix}@example.test','password':pwd,'name':'Teacher '+label.upper(),'school':'Integration School','region':'NCR','role':'Admin'},201);session=client.session();client.user_id=result['id'];check(f'{label}: signed-in registration and ownership',session['authenticated'] and session['profile']['id']==result['id']);check(f'{label}: role escalation ignored',session['account']['roles']==['Teacher'])
check('duplicate email rejected',Client().call('/api/auth/register',{'email':f'a-{suffix}@example.test','password':pwd,'name':'Duplicate','school':'School','region':'NCR'})[0]==400)
check('invalid registration region rejected',guest.call('/api/auth/register',{'email':f'invalid-{suffix}@example.test','password':pwd,'name':'Bad region','school':'School','region':'Not a region'})[0]==400)
check('teacher admin access denied',a.call('/api/admin/summary')[0]==403)
status(admin,'/api/auth/login',{'email':'admin@starlink.local','password':pwd},200);check('administrator identity role', 'Admin' in admin.session()['account']['roles'])
check('wrong password denied',guest.call('/api/auth/login',{'email':f'a-{suffix}@example.test','password':'Incorrect!42'})[0]==401)
status(a,'/api/profile',{'name':'Teacher A updated','school':'Real School','region':'NCR','subject':'Science','bio':'Teaching investigations.'},200,'PUT');check('profile belongs to signed-in account',a.session()['profile']['name']=='Teacher A updated')
check('other account profile unchanged',b.session()['profile']['name']=='Teacher B')
check('invalid profile region rejected',a.call('/api/profile',{'name':'A','school':'School','region':'invalid'},'PUT')[0]==400)
check('public profile permanent link',guest.call('/educators/'+a.user_id)[0]==200 and guest.call('/api/educators/'+a.user_id)[1]['name']=='Teacher A updated')
check('public profile has no email/password fields','passwordHash' not in json.dumps(guest.call('/api/educators/'+a.user_id)[1]) and 'email' not in guest.call('/api/educators/'+a.user_id)[1])
check('empty draft rejected',a.call('/api/resources',{'title':' '})[0]==400)
draft=status(a,'/api/resources',{'title':'Private draft '+suffix},201);rid=draft['id'];revision=draft['revision']
check('draft excluded from public workspace',rid not in [r['id'] for r in guest.call('/api/data')[1]['resources']])
check('draft private to author',guest.call('/api/resources/'+rid)[0]==404 and b.call('/api/resources/'+rid)[0]==404)
check('draft accessible to owner',a.call('/api/resources/'+rid+'?preview=true')[0]==200)
check('foreign edit denied',b.call('/api/resources/'+rid,{'title':'Steal','revision':revision},'PUT')[0]==403)
check('incomplete publication rejected',a.call('/api/resources/'+rid+'/publish',{'revision':revision})[0]==400)
check('executable upload rejected',a.upload('script.exe',b'MZbad')[0]==400)
check('spoofed PDF rejected',a.upload('fake.pdf',b'plain text')[0]==400)
check('invalid UTF8 rejected',a.upload('bad.txt',b'\xff\x00')[0]==400)
check('oversized text rejected',a.upload('large.txt',b'a'*(1024*1024+1))[0]==400)
check('oversized document rejected',a.upload('large.pdf',b'%PDF-'+b'a'*(10*1024*1024)+b'%%EOF')[0]==400)
check('spoofed DOCX rejected',a.upload('fake.docx',b'not a zip')[0]==400)
# Validate the actual supported document paths, not just filename extensions.
fixture=io.BytesIO()
with zipfile.ZipFile(fixture,'w') as z:
 z.writestr('[Content_Types].xml','<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/></Types>')
 z.writestr('word/document.xml','<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body><w:p><w:r><w:t>Classroom worksheet</w:t></w:r></w:p></w:body></w:document>')
valid_docx=fixture.getvalue();docx=a.upload('worksheet.docx',valid_docx)
check('structured DOCX accepted',docx[0]==201 and docx[1]['format']=='DOCX')
invalid=io.BytesIO()
with zipfile.ZipFile(invalid,'w') as z:
 z.writestr('[Content_Types].xml','not XML');z.writestr('word/document.xml','not XML')
check('malformed DOCX XML rejected',a.upload('malformed.docx',invalid.getvalue())[0]==400)
from pathlib import Path
pdf_bytes=(Path(__file__).resolve().parent.parent/'output/implementation-2026-11-22/classroom-walkthrough.pdf').read_bytes()
pdf=a.upload('worksheet.pdf',pdf_bytes)
check('real rendered PDF accepted',pdf[0]==201 and pdf[1]['format']=='PDF')

file=status if False else a.upload('classroom-notes.txt',b'Valid UTF-8 teacher worksheet.\nMeasure, record, discuss.');assert file[0]==201,file;fid=file[1]['id'];check('validated file stored without path disclosure','storageName' not in file[1] and file[1]['format']=='TXT')
foreign=b.upload('other.txt',b'Other teacher document.');assert foreign[0]==201
full={'title':'Offline investigation '+suffix,'subject':'Science','region':'NCR','type':'Lesson plan','summary':'A printable observation activity for a large class without an internet connection.','gradeLevel':'Grade 7','language':'English','requirements':'Offline, Large class','license':'CC BY 4.0','fileId':fid,'revision':revision}
check('foreign attachment rejected',a.call('/api/resources/'+rid,{**full,'fileId':foreign[1]['id']},'PUT')[0]==403)
check('stale draft edit rejected',a.call('/api/resources/'+rid,{**full,'revision':0},'PUT')[0]==409)
updated=status(a,'/api/resources/'+rid,full,200,'PUT');revision=updated['revision']
check('private attachment denied to other teacher',b.call('/api/resources/'+rid+'/file')[0]==404)
check('author preview download returns exact bytes',a.call('/api/resources/'+rid+'/file?preview=true')[1]==b'Valid UTF-8 teacher worksheet.\nMeasure, record, discuss.')
published=status(a,'/api/resources/'+rid+'/publish',{'revision':revision},200);revision=published['revision']
check('published resource publicly discoverable',guest.call('/api/resources/'+rid)[1]['status']=='Published')
check('resource permanent URL loads app',guest.call('/resources/'+rid)[0]==200)
check('download requires account',guest.call('/api/resources/'+rid+'/file')[0]==401)
check('authorized document download',b.call('/api/resources/'+rid+'/file')[0]==200)
text_preview=b.call('/api/resources/'+rid+'/file?inline=true')
check('UTF8 text previews inline',text_preview[0]==200 and text_preview[2].get('Content-Type','').startswith('text/plain') and 'attachment' not in text_preview[2].get('Content-Disposition',''))

check('combined classroom filters',any(r['id']==rid for r in guest.call('/api/resources?grade=Grade%207&format=TXT&language=English&requirement=Offline&subject=Science&region=NCR')[1]['resources']))
check('filter excludes mismatching grade',rid not in [r['id'] for r in guest.call('/api/resources?grade=Grade%208')[1]['resources']])
collections=b.call('/api/collections')[1]['collections'];default=collections[0]['id']
status(b,f'/api/collections/{default}/resources/{rid}',{},200,'PUT');status(b,f'/api/collections/{default}/resources/{rid}',{},200,'PUT')
check('bookmark operation is idempotent',b.call('/api/collections')[1]['collections'][0]['resourceIds'].count(rid)==1)
check('foreign collection modification denied',a.call(f'/api/collections/{default}/resources/{rid}',{},'PUT')[0]==403)
newcol=status(b,'/api/collections',{'name':'Grade 7 '+suffix},201);status(b,'/api/collections/'+newcol['id'],{'name':'Science sequence '+suffix},200,'PUT')
check('collection rename persisted',any(c['name']=='Science sequence '+suffix for c in b.call('/api/collections')[1]['collections']))
check('private collections isolated',default not in [c['id'] for c in a.call('/api/collections')[1]['collections']])
secondB=Client();status(secondB,'/api/auth/login',{'email':f'b-{suffix}@example.test','password':pwd},200);secondB.session();check('shelf available in a separate signed-in session',rid in secondB.call('/api/collections')[1]['collections'][0]['resourceIds'])
thread=status(b,'/api/topics',{'title':'How to run this activity? '+suffix,'body':'How can I adapt this for a 40-minute lesson?','region':'NCR','tags':'science, offline','resourceId':rid},201);tid=thread['id']
check('resource discussion linked',guest.call('/api/topics/'+tid)[1]['resourceId']==rid)
check('discussion permanent URL loads',guest.call('/discussions/'+tid)[0]==200)
check('resource author receives question notification',any(n['url']=='/discussions/'+tid for n in a.call('/api/notifications')[1]))
check('foreign topic edit denied',a.call('/api/topics/'+tid,{'title':'No','body':'No','region':'NCR','revision':1},'PUT')[0]==403)
status(a,'/api/topics/'+tid+'/follow',{},200)
reply=status(a,'/api/topics/'+tid+'/replies',{'body':'Use three observation stations and a shared record sheet.'},201);replyid=reply['id']
check('reply attached to correct discussion',any(r['id']==replyid for r in b.call('/api/topics/'+tid)[1]['replies']))
check('question author receives reply notification',any(n['url']=='/discussions/'+tid and 'replied' in n['message'] for n in b.call('/api/notifications')[1]))
check('foreign reply edit denied',b.call('/api/replies/'+replyid,{'body':'No','revision':1},'PUT')[0]==403)
status(a,'/api/replies/'+replyid,{'body':'Use three observation stations and printed sheets.','revision':1},200,'PUT')
check('stale reply edit rejected',a.call('/api/replies/'+replyid,{'body':'No','revision':1},'PUT')[0]==409)
helpful=status(b,'/api/topics/'+tid+'/helpful',{'replyId':replyid,'revision':1},200)
check('helpful answer persisted',b.call('/api/topics/'+tid)[1]['helpfulReplyId']==replyid)
check('only question author marks helpful',a.call('/api/topics/'+tid+'/helpful',{'replyId':replyid,'revision':helpful['revision']})[0]==403)
check('reply author receives helpful notification',any('marked helpful' in n['message'] for n in a.call('/api/notifications')[1]))
updatedTopic=status(b,'/api/topics/'+tid,{'title':'Revised activity question '+suffix,'body':'What timing works for a 40-minute lesson?','region':'NCR','tags':'science, timing','resourceId':rid,'revision':helpful['revision']},200,'PUT');check('author topic edit persisted','timing' in guest.call('/api/topics/'+tid)[1]['tags'])
# Concurrent writes on separate HTTP requests retain every reply.
pre=len(guest.call('/api/topics/'+tid)[1]['replies'])
with concurrent.futures.ThreadPoolExecutor(max_workers=8) as pool:results=list(pool.map(lambda i:a.call('/api/topics/'+tid+'/replies',{'body':f'Concurrent reply {i}'})[0],range(12)))
check('12 simultaneous replies retained',all(c==201 for c in results) and len(guest.call('/api/topics/'+tid)[1]['replies'])==pre+12)
# Replacement files retain the previous public version until explicit publication.
old_revision=revision
replacement=status(a,'/api/resources/'+rid,{**full,'fileId':pdf[1]['id'],'revision':revision},200,'PUT');revision=replacement['revision']
check('replacement PDF remains private before publication',b.call('/api/resources/'+rid+'/file')[1]==b'Valid UTF-8 teacher worksheet.\nMeasure, record, discuss.' and a.call('/api/resources/'+rid+'/file?preview=true')[1]==pdf_bytes)
status(a,'/api/resources/'+rid+'/publish',{'revision':revision},200);revision=a.call('/api/resources/'+rid)[1]['revision']
check('published PDF replacement downloads exactly',b.call('/api/resources/'+rid+'/file')[1]==pdf_bytes)
inline_pdf=b.call('/api/resources/'+rid+'/file?inline=true');check('PDF inline preview supports browser display',inline_pdf[0]==200 and inline_pdf[2].get('Content-Type','').startswith('application/pdf') and 'attachment' not in inline_pdf[2].get('Content-Disposition',''))
replacement=status(a,'/api/resources/'+rid,{**full,'fileId':docx[1]['id'],'revision':revision},200,'PUT');revision=replacement['revision'];status(a,'/api/resources/'+rid+'/publish',{'revision':revision},200);revision=a.call('/api/resources/'+rid)[1]['revision']
check('published DOCX replacement downloads exactly',b.call('/api/resources/'+rid+'/file')[1]==valid_docx)
full['fileId']=docx[1]['id']
# Published edits remain private until republished.
full.update(title='Updated offline investigation '+suffix,revision=revision)
status(a,'/api/resources/'+rid,full,200,'PUT');working=a.call('/api/resources/'+rid+'?preview=true')[1];revision=working['revision']
check('unpublished edit private while original stays published',guest.call('/api/resources/'+rid)[1]['title']!=full['title'] and working['title']==full['title'])
check('other teacher cannot preview pending edit',b.call('/api/resources/'+rid+'?preview=true')[1]['title']!=full['title'])
status(a,'/api/resources/'+rid+'/publish',{'revision':revision},200);revision=a.call('/api/resources/'+rid)[1]['revision']
check('republish updates public version',guest.call('/api/resources/'+rid)[1]['title']==full['title'])
check('saved-resource update notification',any('resource was updated' in n['message'] for n in b.call('/api/notifications')[1]))
notes=b.call('/api/notifications')[1];nid=notes[0]['id'];check('foreign notification denied',a.call('/api/notifications/'+nid+'/read',{})[0]==403)
status(b,'/api/notifications/'+nid+'/read',{},200);check('read status persisted',next(n for n in b.call('/api/notifications')[1] if n['id']==nid)['isRead'])
status(b,'/api/notifications/read-all',{},200);check('mark all read is account scoped',all(n['isRead'] for n in b.call('/api/notifications')[1]))
# Report, moderate, notify, restore, and audit.
report=status(b,'/api/reports',{'targetType':'reply','targetId':replyid,'reason':'Other','detail':'Integration review of this sample reply.'},201);reportid=report['id']
check('duplicate pending report rejected',b.call('/api/reports',{'targetType':'reply','targetId':replyid,'reason':'Other'})[0]==409)
check('teacher moderation denied',b.call('/api/admin/reports')[0]==403)
queue=admin.call('/api/admin/reports')[1];case=next(x for x in queue if x['report']['id']==reportid);check('admin queue contains content and reason',bool(case['body']) and case['report']['reason']=='Other')
check('moderation requires explanation',admin.call('/api/admin/reports/'+reportid+'/resolve',{'decision':'Hide','note':'','revision':1})[0]==400)
status(admin,'/api/admin/reports/'+reportid+'/resolve',{'decision':'Hide','note':'Hidden during integration review.','revision':1},200)
visible=guest.call('/api/topics/'+tid)[1];check('hidden reply removed from public conversation',replyid not in [r['id'] for r in visible['replies']])
check('hidden helpful reply no longer marked helpful',visible['helpfulReplyId'] is None)
check('moderation decision reaches author',any('Moderation decision' in n['message'] for n in a.call('/api/notifications')[1]))
check('moderation decision reaches reporter',any('Moderation decision' in n['message'] for n in b.call('/api/notifications')[1]))
check('duplicate resolution denied',admin.call('/api/admin/reports/'+reportid+'/resolve',{'decision':'Dismiss','note':'Duplicate should fail.','revision':1})[0]==409)
check('decision audit recorded',any(x['reportId']==reportid and x['action']=='Hide' for x in admin.call('/api/admin/moderation-log')[1]))
status(admin,'/api/admin/reports/'+reportid+'/restore',{'decision':'Restore','note':'Restored after integration review.','revision':2},200)
check('restoration brings back content',replyid in [r['id'] for r in guest.call('/api/topics/'+tid)[1]['replies']])
check('restoration audit retained',any(x['reportId']==reportid and x['action']=='Restore' for x in admin.call('/api/admin/moderation-log')[1]))
check('restoration receipt shows current explanation',next(x for x in b.call('/api/me/reports')[1] if x['id']==reportid)['decisionNote']=='Restored after integration review.')
check('restoration notifies reporter',any('content was restored' in n['message'] for n in b.call('/api/notifications')[1]))
# Archive is reversible, and private files disappear from public access.
status(a,'/api/resources/'+rid+'/archive',{'revision':revision},200);archived=a.call('/api/me/resources')[1];revision=next(x for x in archived if x['id']==rid)['revision']
check('archive removes public resource and download',guest.call('/api/resources/'+rid)[0]==404 and b.call('/api/resources/'+rid+'/file')[0]==404)
check('archive hides resource-linked discussion',guest.call('/api/topics/'+tid)[0]==404)
check('archived bookmark retained with unavailable state',rid in b.call('/api/collections')[1]['collections'][0]['resourceIds'] and b.call('/api/collections')[1]['unavailableCount']>=1)
status(a,'/api/resources/'+rid+'/restore',{'revision':revision},200);revision=a.call('/api/resources/'+rid+'?preview=true')[1]['revision'];status(a,'/api/resources/'+rid+'/publish',{'revision':revision},200)
check('restore and republish restores collection availability',rid in [r['id'] for r in b.call('/api/collections')[1]['resources']])
# Admin report and backup use the real persistent state.
check('administrator analytics available',admin.call('/api/admin/summary')[0]==200)
csvdata=admin.call('/api/admin/report');check('CSV report downloadable with timestamp',csvdata[0]==200 and b'Generated UTC' in csvdata[1])
backup=admin.call('/api/admin/backup',{});check('database and attachments included in backup',backup[0]==200 and 'starlink.db' in zipfile.ZipFile(io.BytesIO(backup[1])).namelist() and any(x.startswith('files/') for x in zipfile.ZipFile(io.BytesIO(backup[1])).namelist()))
status(b,f'/api/collections/{default}/resources/{rid}',None,200,'DELETE');check('bookmark removal persists',rid not in b.call('/api/collections')[1]['collections'][0]['resourceIds'])
status(a,'/api/topics/'+tid+'/follow',None,200,'DELETE');check('unfollow persists',not a.call('/api/topics/'+tid)[1]['following'])
status(a,'/api/auth/logout',{},200);a.session();check('logout removes identity',not a.session()['authenticated']);check('logout denies protected writes',a.call('/api/resources',{'title':'Forbidden'})[0]==401)
status(admin,'/api/auth/logout',{},200);admin.session();check('admin logout denies report download',admin.call('/api/admin/report')[0]==401)
check('old passcode shortcut removed',guest.call('/api/admin/login',{'passcode':'demo-admin'})[0]==404)
# Exercise the route matcher after all three page routes have been visited.
for iteration in range(3):
 check(f'permanent routes remain unambiguous on revisit {iteration+1}',all(guest.call(p)[0]==200 for p in ['/resources/'+rid,'/discussions/'+tid,'/educators/'+b.user_id,'/','/educators/p3']))
print(json.dumps({'server':base,'passed':len(checks),'run':suffix,'resourceId':rid,'topicId':tid,'checks':checks},indent=2))

"""Схемы для Practice-04. Координаты в пикселях. Запускать Python 3."""
from pathlib import Path
from html import escape
def start(title,h):
 global parts
 parts=[f'<svg xmlns="http://www.w3.org/2000/svg" width="1160" height="{h}" viewBox="0 0 1160 {h}"><title>{title}</title><defs><marker id="arrow" markerWidth="10" markerHeight="10" refX="9" refY="5" orient="auto"><path d="M1 1L9 5L1 9" fill="none" stroke="#285663"/></marker></defs><rect width="100%" height="100%" fill="#f4f7f5"/>']
 label(32,40,title,24,'start')
def label(x,y,t,size=16,align='middle',color='#143847'):
 parts.append(f'<text x="{x}" y="{y}" text-anchor="{align}" font-size="{size}" fill="{color}" font-family="Arial, sans-serif">{escape(t)}</text>')
def rect(x,y,w,h,fill='white',r=0):
 parts.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{fill}" stroke="#285663" stroke-width="1.5"/>')
def line(points,dash=False,arrow=True):
 style=(' stroke-dasharray="7 5"' if dash else '')+(' marker-end="url(#arrow)"' if arrow else '')
 parts.append(f'<polyline points="{points}" stroke="#285663" stroke-width="1.6" fill="none"{style}/>')
def end(name):
 Path(__file__).with_name(name+'.svg').write_text('\n'.join(parts+['</svg>']),encoding='utf8')
def box(x,y,title,fields,methods):
 rect(x,y,340,178)
 rect(x,y,340,36,'#16555b')
 label(x+170,y+24,title,18,color='white')
 for i,v in enumerate(fields.split(';')):label(x+12,y+59+i*20,v,15,'start')
 line(f'{x},{y+90} {x+340},{y+90}',False,False)
 for i,v in enumerate(methods.split(';')):label(x+12,y+111+i*20,v,15,'start')
def classes(name,title,items,edges):
 start(title,590)
 for (x,y),data in zip([(20,85),(410,85),(800,85),(20,375),(410,375),(800,375)],items):box(x,y,*data)
 for path,dash in edges:line(path,dash)
 end(name)
classes('Placement','01   /   Размещение защитника',[
('DeploymentHud','− cards : VisualElement[]','+ Hit(out card : int) : bool;+ Refresh(g : GameManager)'),
('GameManager','− cells : GameObject[,];+ selected : int','+ SelectCard(i : int);− CanPlace(x : int, y : int) : bool;+ TryPlace(x : int, y : int)'),
('GridPlane','+ rows, columns : int;+ cellSize : float','+ TryGetCell(point, out x, out y) : bool;+ GetCellCenter(column, row) : Vector3'),
('OfficeDesk','− models : GameObject[]','+ Model(obj : GameObject, type : int)'),
('UnitHealth','+ HP, Lane : int','+ Setup(hp, lane, enemy = false)'),
('Stapler','+ damage : int;+ interval : float','− OnEnable();− Update()')],
[('410,160 360,160',0),('750,160 800,160',0),('470,263 470,310 190,310 190,375',0),('580,263 580,375',1),('690,263 690,310 970,310 970,375',1)])
classes('Combat','02   /   Бой на линии',[
('Stapler','− self : UnitHealth;+ projectilePrefab : GameObject','− Update()'),
('StapleProjectile','− target : UnitHealth;+ damage : int','+ SetTarget(newTarget, projectileDamage);− Update()'),
('HeroCombat','+ reach, interval : float;+ damage : int','+ Attack()'),
('EnemyAI','− self : UnitHealth;+ match : GameManager','+ Setup(game, kind, lane);− Update()'),
('UnitHealth','+ HP, Lane : int;+ IsEnemy : bool','+ Nearest(reach, forwardOnly) : UnitHealth;+ TakeDamage(amount : int);+ LimitMove(destination : float) : float'),
('HitFeedback','+ visual : Transform;+ renderers : Renderer[]','+ PlayHit()')],
[('360,165 410,165',1),('580,263 580,375',0),('970,263 970,315 690,315 690,375',1),('190,263 190,315 465,315 465,375',0),('360,437 410,437',0),('410,488 360,488',1),('750,460 800,460',1)])
start('03   /   Состав уровня и появление врагов',600)
box(20,85,'GameManager','+ levels : Level[];− enemies : List<GameObject>','− BeginWave(wait);− Spawn(lane, kind);+ Breach()')
box(410,85,'Level','+ waves : Wave[]','')
box(800,85,'Wave','+ enemies : SpawnPoint[]','')
box(800,375,'SpawnPoint','+ lane : int; + delay : float;+ kind : EnemyAI.Kind','')
box(20,375,'EnemyAI','+ match : GameManager;− stats : Stats','+ Setup(game, kind, lane);− Update()')
box(410,375,'EnemyAI.Stats','+ health, damage, reward : int;+ speed, interval : float','+ Stats(hp, move, hit, delay, income)')
for x in [360,750]:
 parts.append(f'<path d="M{x} 170l10 -6 10 6 -10 6Z" fill="#143847"/>')
 line(f'{x+20},170 {x+50},170',False,False)
 label(x+35,159,'*')
parts.append('<path d="M970 263l-6 10 6 10 6 -10Z" fill="#143847"/>')
line('970,283 970,375',False,False)
label(985,362,'*')
line('360,460 410,460')
label(385,446,'1')
line('115,263 115,375',True)
label(78,321,'Setup')
line('255,375 255,263')
label(293,321,'match')
label(580,318,'*   любое число записей в массиве')
label(580,343,'Kind = Отчёт, Долги, Дедлайн')
end('Waves')
start('04   /   Установка Степлера · успешный путь',1120)
xs=[75,290,508,705,890,1070]
for x,n in zip(xs,['Игрок',':GameManager',':DeploymentHud',':GridPlane',':UnitHealth',':OfficeDesk']):
 rect(x-70,65,140,43,'#d7efe5',6)
 label(x,92,n,15)
 line(f'{x},108 {x},1090',True,False)
def msg(y,a,b,t,back=False):
 x,z=xs[a],xs[b]
 if a==b:
  line(f'{x},{y} {x+40},{y} {x+40},{y+21} {x},{y+21}')
  label(x+50,y+15,t,16,'start')
 else:
  line(f'{x},{y} {z},{y}',back)
  label((x+z)/2,y-7,t,15)
msg(155,0,1,'Клавиша 2')
msg(180,1,1,'HandleInput → SelectCard(1) → Available(1) → selected = 1')
msg(246,1,2,'Refresh(this)')
rect(18,264,1120,32,'#f9e4ac')
label(580,286,'Следующий кадр с ЛКМ · GameManager.LateUpdate вызывает HandleInput')
msg(340,0,1,'ЛКМ по полю')
msg(389,1,2,'Hit(out card)')
msg(433,2,1,'false',True)
msg(454,1,1,'ScreenPointToRay и Collider.Raycast → hit.point')
msg(520,1,3,'TryGetCell(hit.point, out x, out y)')
msg(560,3,1,'true, x = 0, y = 1',True)
msg(601,1,3,'GetCellCenter(0, 1) для подсветки')
msg(621,1,1,'CanPlace(0, 1) → true · зелёная подсветка')
msg(668,1,1,'TryPlace(0, 1) → CanPlace(0, 1) → true')
msg(715,1,1,'Скрыть подсветку, Instantiate(shooterPrefab)')
msg(778,1,3,'GetCellCenter(0, 1) для позиции копии')
msg(826,1,4,'Setup(50, 1) на копии')
msg(874,1,5,'Model(obj, 1)')
msg(900,1,1,'Включить Stapler, записать cells[0,1], вызвать SetActive(true)')
msg(956,1,1,'Списать 75, задать ready[1] = Time.time + 5, сбросить selected')
msg(1038,1,2,'Refresh(this)')
label(580,1097,'Внутренние вызовы GetCellCenter в обеих проверках CanPlace свёрнуты.',15)
end('Sequence')
start('05   /   Установка Степлера · одна попытка',1210)
def dot(x,y,final=False):
 if final:parts.append(f'<circle cx="{x}" cy="{y}" r="14" fill="white" stroke="#143847" stroke-width="2"/>')
 parts.append(f'<circle cx="{x}" cy="{y}" r="9" fill="#143847"/>')
dot(390,73)
line('390,82 390,102')
def act(y,t):
 rect(85,y,610,44,'#d7efe5',15)
 label(390,y+28,t)
def decision(y,t,fail):
 line(f'390,{y} 640,{y+42} 390,{y+84} 140,{y+42} 390,{y}',False,False)
 label(390,y+48,t)
 line(f'640,{y+42} 762,{y+42}')
 label(692,y+33,'[нет]')
 rect(762,y+19,312,46,'#f9e4ac',14)
 label(918,y+48,fail,15)
 line(f'1074,{y+42} 1104,{y+42}')
 dot(1118,y+42,True)
 line(f'390,{y+84} 390,{y+120}')
 label(423,y+106,'[да]')
act(102,'Нажать 2 при пустом выборе')
line('390,146 390,170')
decision(170,'Available(1)?','Карточка остаётся невыбранной')
act(290,'Записать selected = 1 и дождаться ЛКМ')
line('390,334 390,354')
decision(354,'Курсор вне интерфейса?','Обработать щелчок в интерфейсе')
decision(474,'Луч попал и TryGetCell вернул true?','Пропустить установку')
act(594,'CanPlace определяет цвет подсветки. ЛКМ вызывает TryPlace')
line('390,638 390,660')
decision(660,'Повторный CanPlace вернул true?','Сохранить выбор и баланс')
for i,t in enumerate(['Создать копию и задать позицию','Задать 50 HP и линию, добавить модель, включить Stapler','Занять клетку, активировать объект','Списать 75 и запустить перезарядку на 5 с','Снять выбор и обновить интерфейс']):
 y=780+74*i
 act(y,t)
 line(f'390,{y+44} 390,{y+74}')
dot(390,1164,True)
end('Activity')

import os
from pathlib import Path
from PIL import Image

W=H=64
AVATAR_COUNT=150
OUT_DIR=Path(__file__).resolve().parents[2]/'PocketCompany'/'Assets'/'Resources'/'Avatars'
def blank(): return [['.']*W for _ in range(H)]
def rrect(L,x0,y0,x1,y1,c,r=0):
    for y in range(max(0,y0),min(H-1,y1)+1):
        for x in range(max(0,x0),min(W-1,x1)+1):
            ok=True
            for cx,cy in ((x0+r,y0+r),(x1-r,y0+r),(x0+r,y1-r),(x1-r,y1-r)):
                if ((x<x0+r and cx==x0+r) or (x>x1-r and cx==x1-r)) and ((y<y0+r and cy==y0+r) or (y>y1-r and cy==y1-r)):
                    if (x-cx)**2+(y-cy)**2>r*r+r*0.8: ok=False
            if ok: L[y][x]=c
def px(L,pts,c):
    for x,y in pts:
        if 0<=x<W and 0<=y<H: L[y][x]=c
def hl(L,pts):
    for x,y in pts:
        if 0<=x<W and 0<=y<H and L[y][x]=='H': L[y][x]='h'
def recolor(L,x0,y0,x1,y1,frm,to):
    for y in range(max(0,y0),min(H-1,y1)+1):
        for x in range(max(0,x0),min(W-1,x1)+1):
            if L[y][x] in frm: L[y][x]=to

# ---------------- head (standard position, chin at y31) ----------------
def head(L,girl):
    rrect(L,18,8,45,31,'S',7)
    rrect(L,16,18,19,24,'S',1); rrect(L,44,18,47,24,'S',1)
    for ex in (24,38):
        rrect(L,ex,20,ex+2,22,'K'); L[20][ex+2]='W'
    if girl: L[19][23]='K'; L[19][41]='K'
    for x in range(23,28): L[17][x]='K'; L[17][64-x]='K'
    px(L,[(30,27),(31,27),(32,27),(33,27)],'M')
    L[24][31]='s'; L[24][32]='s'
def h_short(L):
    rrect(L,17,3,46,15,'H',8)
    rrect(L,17,10,20,21,'H',1); rrect(L,43,10,46,21,'H',1)
    for x,y0 in [(21,16),(22,17),(23,16),(24,15),(25,15),(26,16),(27,17),(28,16),(29,15),(30,15),(31,15),(32,16),(33,15),(40,16),(41,16),(42,17)]:
        for y in range(15,y0+1): L[y][x]='H'
    hl(L,[(24,6),(25,6),(26,6),(27,5),(28,5),(29,5),(30,5),(23,7),(24,7),(25,7),(26,7),(22,8),(23,8),(24,8),(22,9),(23,9)])
def h_buzz(L):
    rrect(L,17,6,46,14,'H',7); rrect(L,17,10,19,18,'H'); rrect(L,44,10,46,18,'H')
    hl(L,[(25,8),(26,8),(27,7),(28,7),(29,7),(24,9),(25,9)])
def h_bald(L):
    rrect(L,17,12,19,20,'H'); rrect(L,44,12,46,20,'H')
    px(L,[(24,10),(25,10),(26,10),(23,11),(24,11)],'W')
def h_side(L):
    rrect(L,17,3,46,15,'H',8); rrect(L,17,10,20,21,'H',1); rrect(L,43,10,46,19,'H',1)
    for x in range(21,43):
        for y in range(15,19-(x-21)//4+1): L[y][x]='H'
    hl(L,[(x,8+(x-22)//5) for x in range(22,40)])
def h_long(L):
    rrect(L,16,4,47,16,'H',9); rrect(L,15,12,22,44,'H',3); rrect(L,41,12,48,44,'H',3)
    for x in range(21,43):
        if abs(x-31.5)>2: L[15][x]='H'; L[16][x]='H'
    rrect(L,21,15,23,22,'H'); rrect(L,40,15,42,22,'H')
    hl(L,[(x,7) for x in range(22,29)]+[(x,8) for x in range(21,26)]+[(17,y) for y in range(16,38)])
def h_bob(L):
    rrect(L,16,3,47,16,'H',9); rrect(L,15,12,23,29,'H',2); rrect(L,40,12,48,29,'H',2)
    for x in range(21,43): L[16][x]='H'; L[15][x]='H'
    for x in range(21,43,3): L[17][x]='H'
    hl(L,[(x,6) for x in range(23,31)]+[(x,7) for x in range(21,26)]+[(17,y) for y in range(14,26)])
def h_bun(L):
    rrect(L,17,6,46,15,'H',8); rrect(L,17,10,19,19,'H'); rrect(L,44,10,46,19,'H')
    for x in range(21,30): L[16][x]='H'
    rrect(L,26,1,37,7,'Q',4); px(L,[(x,7) for x in range(28,36)],'R')
    hl(L,[(24,9),(25,9),(26,8),(23,10),(24,10)])
def h_pony(L):
    rrect(L,17,4,46,14,'H',8); rrect(L,17,10,19,19,'H'); rrect(L,44,10,46,19,'H')
    for x in range(21,32): L[15][x]='H'
    for x in range(21,27): L[16][x]='H'
    rrect(L,45,7,52,12,'H',2); rrect(L,47,10,53,36,'H',3)
    px(L,[(x,12) for x in range(47,54)]+[(x,13) for x in range(47,54)],'R')
    hl(L,[(x,6) for x in range(23,30)]+[(22,7),(23,7),(24,7)]+[(49,y) for y in range(15,32)])
def h_afro(L):
    rrect(L,12,1,51,19,'H',13); rrect(L,13,10,21,25,'H',4); rrect(L,42,10,50,25,'H',4)
    for x in range(21,43):
        if (x//3)%2==0: L[17][x]='H'
    for y in range(H):
        for x in range(W):
            if L[y][x]=='H':
                edge=any(not(0<=x+dx<W and 0<=y+dy<H) or L[y+dy][x+dx]=='.' for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)))
                if edge and (x+y)%4==0: L[y][x]='.'
    for cx,cy in [(18,8),(24,5),(31,4),(38,5),(44,8),(16,15),(47,15),(21,12),(42,12),(28,9),(35,9),(16,21),(47,21)]:
        px(L,[(cx,cy),(cx+1,cy+1),(cx+2,cy)],'g')
    hl(L,[(x,y) for x in range(22,30) for y in (3,4) if (x+y)%3])
def h_mohawk(L):
    rrect(L,17,7,46,14,'g',7); rrect(L,17,10,19,18,'g'); rrect(L,44,10,46,18,'g')
    rrect(L,27,0,36,13,'H',3); hl(L,[(29,y) for y in range(2,11)])
def beard(L):
    for y in range(20,32):
        for x in range(18,46):
            if L[y][x] in ('S','s') and (y>=25 or x<=20 or x>=43): L[y][x]='H'
    px(L,[(30,27),(31,27),(32,27),(33,27)],'M'); px(L,[(31,24),(32,24)],'s')
def h_curly(L):
    rrect(L,16,3,47,15,'H',9); rrect(L,15,10,20,22,'H',2); rrect(L,43,10,48,22,'H',2)
    for cx in range(18,46,5): rrect(L,cx-3,1,cx+3,7,'H',3)
    for cx in range(14,50,6): rrect(L,cx-2,12,cx+2,18,'H',2)
    for x in range(21,43):
        if (x//3)%2==0: L[16][x]='H'
    hl(L,[(x,4) for x in range(20,28)]+[(x,5) for x in range(19,24)]+[(x,8) for x in range(31,36)])
def h_twin(L):
    rrect(L,17,5,46,15,'H',8); rrect(L,17,10,19,20,'H'); rrect(L,44,10,46,20,'H')
    for x in range(21,30): L[16][x]='H'
    for x in range(34,42): L[16][x]='H'
    rrect(L,10,1,20,10,'Q',4); rrect(L,43,1,53,10,'Q',4)
    px(L,[(x,10) for x in range(13,19)]+[(x,10) for x in range(45,51)],'R')
    hl(L,[(23,8),(24,8),(25,7),(26,7),(22,9),(23,9)])
def h_spiky(L):
    rrect(L,17,5,46,15,'H',7); rrect(L,17,10,20,19,'H',1); rrect(L,43,10,46,19,'H',1)
    for i,cx in enumerate(range(19,46,5)):
        tip=0 if i%2==0 else 2
        for y in range(tip,7):
            w=(y-tip)//2
            for x in range(cx-w,cx+w+1): L[y][x]='H'
    for x in range(21,43,4):
        L[16][x]='H'; L[16][x+1]='H'; L[17][x]='H'
    hl(L,[(x,7) for x in range(22,30)]+[(21,8),(22,8),(23,8)])
def h_braid(L):
    rrect(L,17,4,46,15,'H',8); rrect(L,17,10,20,22,'H',1); rrect(L,43,10,46,22,'H',1)
    for x in range(21,32): L[15][x]='H'; L[16][x]='H'
    for x in range(21,26): L[17][x]='H'
    for k,y in enumerate(range(20,44,4)):
        rrect(L,44+(k%2),y,49+(k%2),y+4,'H',2)
    px(L,[(x,44) for x in range(45,50)]+[(x,45) for x in range(45,50)],'R')
    hl(L,[(x,6) for x in range(23,30)]+[(22,7),(23,7),(24,7)]+[(46,y) for y in range(21,42,4)])
HAIR={'short':h_short,'buzz':h_buzz,'bald':h_bald,'side':h_side,'long':h_long,'bob':h_bob,'bun':h_bun,'pony':h_pony,'afro':h_afro,'mohawk':h_mohawk,'curly':h_curly,'twin':h_twin,'spiky':h_spiky,'braid':h_braid}
# accessories on head layer
def glasses(L):
    for fx,ex in ((22,24),(36,38)):
        rrect(L,fx,18,fx+6,24,'K',1); rrect(L,fx+1,19,fx+5,23,'l')
        rrect(L,ex,20,ex+2,22,'K'); L[20][ex+2]='W'
    for x in range(29,36): L[20][x]='K'
    for x in (19,20,21): L[20][x]='K'
    for x in (43,44): L[20][x]='K'
def headphones(L):
    for y in range(0,20):
        for x in range(13,51):
            d=((x-31.5)**2/18.5**2+(y-17)**2/16**2)
            if 0.86<d<1.0 and y<17: L[y][x]='A'
    rrect(L,12,15,18,26,'A',2); rrect(L,45,15,51,26,'A',2)
    rrect(L,13,17,15,24,'a'); rrect(L,48,17,50,24,'a')
def cap(L):
    recolor(L,0,0,63,13,'Hhg','.')
    rrect(L,17,2,46,14,'A',8); rrect(L,15,12,48,15,'a',1)
    rrect(L,29,5,34,9,'W',1)
def beanie(L):
    recolor(L,0,0,63,12,'Hhg','.')
    rrect(L,17,2,46,13,'A',8); rrect(L,16,11,47,15,'a',1)
    for x in range(18,46,3): px(L,[(x,y) for y in range(4,11)],'a')
    rrect(L,29,0,34,4,'W',2)

# ---------------- body ----------------
BUILD={'slim':(10,6,8),'normal':(13,7,10),'heavy':(16,8,12)}   # half-width, arm width, leg width
HEIGHT={'tall':(10,19),'normal':(8,19),'short':(5,16)}           # leg length, torso height
def geom(build,height):
    hw,aw,lw=BUILD[build]; ll,th=HEIGHT[height]
    legTop=57-ll; tB=legTop+1; tT=tB-th+1
    cx=32
    return dict(hw=hw,aw=aw,lw=lw,legTop=legTop,tB=tB,tT=tT,cx=cx,x0=cx-hw,x1=cx+hw-1,dy=tT-32,build=build)
def legs(L,g,bottom,shoe):
    cx,lw,lt=g['cx'],g['lw'],g['legTop']
    lx0,lx1,rx0,rx1=cx-1-lw,cx-2,cx+1,cx+lw
    skin_from = {'pants':99,'shorts':lt+5,'skirt':lt,'dress':lt,'tights':99}[bottom]
    col='P'
    rrect(L,lx0,lt,lx1,58,col); rrect(L,rx0,lt,rx1,58,col); rrect(L,lx0,lt,rx1,lt+3,col)
    if bottom in('skirt','dress'):  # bare legs, narrower
        recolor(L,0,lt,63,58,'P','.')
        rrect(L,lx0+2,lt,lx1-1,58,'S'); rrect(L,rx0+1,lt,rx1-2,58,'S')
    elif bottom=='tights':
        recolor(L,0,lt,63,58,'P','.')
        rrect(L,lx0+2,lt,lx1-1,58,'P'); rrect(L,rx0+1,lt,rx1-2,58,'P')
    elif bottom=='shorts':
        recolor(L,0,lt+6,63,58,'P','.')
        rrect(L,lx0+1,lt+6,lx1-1,58,'S'); rrect(L,rx0+1,lt+6,rx1-1,58,'S')
    for y in range(lt+4,57): L[y][cx-1]='.'; L[y][cx]='.' if L[y][cx]=='P' or L[y][cx]=='S' else L[y][cx]
    # shoes
    o='O'
    rrect(L,lx0-2,56,lx1+1,61,o,2); rrect(L,rx0-1,56,rx1+2,61,o,2)
    for x in list(range(lx0-1,lx1+1))+list(range(rx0,rx1+2)): L[60][x]='o'
def arms(L,g,sleeve='long'):
    x0,x1,aw,tT,tB=g['x0'],g['x1'],g['aw'],g['tT'],g['tB']
    rrect(L,x0-aw+1,tT+2,x0+1,tB,'B',3); rrect(L,x1-1,tT+2,x1+aw-1,tB,'B',3)
    rrect(L,x0-aw+2,tB-1,x0,tB+4,'S',2); rrect(L,x1,tB-1,x1+aw-2,tB+4,'S',2)
    if sleeve=='short':
        recolor(L,x0-aw+1,tT+9,x0+1,tB,'B','S'); recolor(L,x1-1,tT+9,x1+aw-1,tB,'B','S')
        for x in range(x0-aw+1,x0+2): L[tT+8][x]='b'
        for x in range(x1-1,x1+aw): L[tT+8][x]='b'
    else:
        for x in range(x0-aw+1,x0+2): L[tB-2][x]='b'
        for x in range(x1-1,x1+aw): L[tB-2][x]='b'
def torso(L,g):
    r=5 if g['build']!='heavy' else 8
    rrect(L,g['x0'],g['tT'],g['x1'],g['tB'],'B',r)
    if g['build']=='heavy':  # belly
        rrect(L,g['x0']+1,g['tT']+6,g['x1']-1,g['tB']+1,'B',8)
def seams(L,g):
    for y in range(g['tT']+7,g['tB']-1): L[y][g['x0']+1]='K'; L[y][g['x1']-1]='K'
def neck(L,g):
    cx,tT=g['cx'],g['tT']; rrect(L,cx-5,tT-1,cx+4,tT+2,'S',1)
def badge(L,g,yy=None):
    cx,tT=g['cx'],g['tT']
    for i in range(6): L[tT+3+i][cx-3+(i>2)]='R'; L[tT+3+i][cx+2-(i>2)]='R'
    y=tT+9; rrect(L,cx-5,y,cx+4,y+7,'W',1); rrect(L,cx-5,y,cx+4,y+1,'C')
    rrect(L,cx-3,y+3,cx-1,y+5,'y'); px(L,[(cx+1,y+3),(cx+2,y+3),(cx+1,y+5),(cx+2,y+5)],'G')
# outfits
def o_hoodie(L,g,opt):
    arms(L,g); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']
    for x in range(g['x0']+1,g['x1']): L[tB-1][x]='b' if L[tB-1][x]=='B' else L[tB-1][x]
    rrect(L,cx-10,tT-1,cx+9,tT+3,'b',3); neck(L,g)
    for y in range(tT+3,tT+9): L[y][cx-6]='W'; L[y][cx+5]='W'
    for x in range(cx-8,cx+8): L[tB-7][x]='b'
    for y in range(tB-7,tB-2): L[y][cx-8]='b'; L[y][cx+7]='b'
    seams(L,g)
def o_shirt(L,g,opt):
    arms(L,g); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']; neck(L,g)
    px(L,[(cx-5,tT),(cx-4,tT+1),(cx-3,tT+2),(cx-5,tT+1),(cx-4,tT+2)],'W')
    px(L,[(cx+4,tT),(cx+3,tT+1),(cx+2,tT+2),(cx+4,tT+1),(cx+3,tT+2)],'W')
    px(L,[(cx-6,tT),(cx+5,tT)],'b')
    rrect(L,cx-2,tT+1,cx+1,tT+2,'T')
    for y in range(tT+3,tT+12): px(L,[(cx-1,y),(cx,y)],'T')
    px(L,[(cx-2,tT+5),(cx+1,tT+5),(cx-2,tT+6),(cx+1,tT+6),(cx-2,tT+7),(cx+1,tT+7)],'T')
    px(L,[(cx-1,tT+12)],'T'); px(L,[(cx,tT+12)],'t')
    for x in range(g['x0'],g['x1']+1):
        if L[tB][x]=='B': L[tB][x]='O'
        if L[tB-1][x]=='B': L[tB-1][x]='O'
    px(L,[(cx-1,tB-1),(cx,tB-1)],'y')
    seams(L,g)
def o_tshirt(L,g,opt):
    arms(L,g,'short'); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']; neck(L,g)
    for x in range(cx-5,cx+5): L[tT+2][x]='b'
    px(L,[(cx-5,tT+1),(cx+4,tT+1)],'b')
    # </> logo
    y=tT+6
    px(L,[(cx-6,y+2),(cx-5,y+1),(cx-4,y),(cx-5,y+3),(cx-4,y+4)],'L')
    px(L,[(cx+1,y-1),(cx+1,y),(cx,y+1),(cx,y+2),(cx-1,y+3),(cx-1,y+4)],'L')
    px(L,[(cx+5,y+2),(cx+4,y+1),(cx+3,y),(cx+4,y+3),(cx+3,y+4)],'L')
    seams(L,g)
def o_blazer(L,g,opt):
    arms(L,g); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']; neck(L,g)
    for y in range(tT,tT+11):
        w=max(1,5-(y-tT)//2)
        for x in range(cx-w,cx+w): L[y][x]='D'
    for i in range(11):
        w=max(1,5-i//2); y=tT+i
        px(L,[(cx-w-1,y),(cx+w,y)],'b'); px(L,[(cx-w-2,y)],'b') if i<6 else None
    if opt.get('tie',True):
        for y in range(tT+1,tT+10): px(L,[(cx-1,y),(cx,y)],'T')
    for y in range(tT+11,tB): L[y][cx-1]='b'
    px(L,[(cx+1,tT+12),(cx+1,tT+15)],'K')
    for x in range(g['x0']+3,g['x0']+8): L[tB-6][x]='b'
    for x in range(g['x1']-7,g['x1']-2): L[tB-6][x]='b'
    seams(L,g)
def o_sweater(L,g,opt):
    arms(L,g); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']; neck(L,g)
    rrect(L,cx-6,tT-1,cx+5,tT+1,'b',1); rrect(L,cx-4,tT-1,cx+3,tT,'S')
    for yy in (tT+7,tT+9):
        recolor(L,0,yy,63,yy+0,'B','L')
    for x in range(0,64):
        if L[tT+8][x]=='B' and x%3==0: L[tT+8][x]='L'
    for x in range(g['x0'],g['x1']+1):
        if L[tB][x]=='B': L[tB][x]='b'
    seams(L,g)
def o_flannel(L,g,opt):
    arms(L,g); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']
    for y in range(H):
        for x in range(W):
            if L[y][x]=='B' and ((x//3)%2==0 or (y//3)%2==0) and not ((x//3)%2==0 and (y//3)%2==0): L[y][x]='b'
            elif L[y][x]=='B' and (x//3)%2==0 and (y//3)%2==0: L[y][x]='k'
    rrect(L,cx-4,tT,cx+3,tB-1,'D'); neck(L,g)
    for y in range(tT,tB): L[y][cx-5]='k'; L[y][cx+4]='k'
    for x in range(cx-4,cx+4): L[tT+2][x]='d'
    seams(L,g)
def o_turtle(L,g,opt):
    arms(L,g); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']
    rrect(L,cx-6,tT-3,cx+5,tT+2,'B',1)
    for x in range(cx-6,cx+6): L[tT-1][x]='b'; L[tT+1][x]='b'
    if opt.get('chain'):
        for i in range(9): px(L,[(cx-4+i,tT+3+(4-abs(i-4))//2)],'y')
    seams(L,g)
def o_dress(L,g,opt):
    arms(L,g,'short'); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']; neck(L,g)
    rrect(L,cx-4,tT-1,cx+3,tT+1,'S',1)
    for x in range(cx-5,cx+5): L[tT+2][x]='b' if L[tT+2][x]=='B' else L[tT+2][x]
    lt=g['legTop']; bot=lt+9
    for i,y in enumerate(range(tB-3,bot+1)):
        w=g['hw']-1+i//2
        for x in range(cx-w,cx+w): L[y][x]='B'
    for x in range(g['x0'],g['x1']+1): L[tB-3][x]='L' if L[tB-3][x]=='B' else L[tB-3][x]
    for i,y in enumerate(range(tB-2,bot+1)):
        if i%1==0:
            for x in range(cx-g['hw']-i//2,cx+g['hw']+i//2,5): 
                if L[y][x]=='B': L[y][x]='b'
    seams(L,g)
def skirt(L,g):
    cx,tB,lt=g['cx'],g['tB'],g['legTop']
    for i,y in enumerate(range(tB-1,lt+8)):
        w=g['hw']-1+i//2
        for x in range(cx-w,cx+w): L[y][x]='E'
    for x in range(64):
        if L[tB-1][x]=='E': L[tB-1][x]='K'
def o_polo(L,g,opt):
    arms(L,g,'short'); torso(L,g); cx,tT,tB=g['cx'],g['tT'],g['tB']; neck(L,g)
    rrect(L,cx-6,tT-1,cx+5,tT+1,'b',1); rrect(L,cx-3,tT,cx+2,tT+1,'S')
    for y in range(tT+2,tT+8): px(L,[(cx-1,y)],'b')
    px(L,[(cx,tT+3),(cx,tT+6)],'W')
    px(L,[(g['x1']-6,tT+6),(g['x1']-5,tT+6),(g['x1']-6,tT+7),(g['x1']-5,tT+7)],'L')
    for x in range(g['x0'],g['x1']+1):
        if L[tB][x]=='B': L[tB][x]='b'
    seams(L,g)
OUT={'hoodie':o_hoodie,'shirt':o_shirt,'tshirt':o_tshirt,'blazer':o_blazer,'sweater':o_sweater,'flannel':o_flannel,'turtle':o_turtle,'dress':o_dress,'polo':o_polo}

def render(c,view='front'):
    g=geom(c['build'],c['height'])
    L=blank()
    bottom=c['bottom']
    legs(L,g,'skirt' if bottom in('skirt','dress') else bottom,None)
    if view=='back':
        body_back(L,g,c)
    else:
        OUT[c['top']](L,g,c.get('opt',{}))
    if bottom=='skirt': skirt(L,g)
    if c.get('badge') and view!='back': badge(L,g)
    Hd=head_back(c) if view=='back' else head_front(c,view=='turn')
    dy=g['dy']
    for y in range(H):
        for x in range(W):
            if Hd[y][x]!='.' and 0<=y+dy<H: L[y+dy][x]=Hd[y][x]
    return finish(L)

def head_front(c,turned):
    Hd=blank(); head(Hd,c['girl']); HAIR[c['hair']](Hd)
    if c.get('beard'): beard(Hd)
    for a in c.get('acc',[]): {'glasses':glasses,'headphones':headphones,'cap':cap,'beanie':beanie}[a](Hd)
    if turned: turn_face(Hd)
    return Hd

def turn_face(Hd,shift=2):
    feature=[(x,y,Hd[y][x]) for y in range(16,29) for x in range(19,45) if Hd[y][x] in 'KWMsl']
    for x,y,_ in feature: Hd[y][x]='S'
    for x,y,ch in feature:
        if Hd[y][x+shift] in 'SKWMsl': Hd[y][x+shift]=ch
    for y in range(16,26):
        for x in range(14,18):
            if Hd[y][x]=='S': Hd[y][x]='.'

BACK_HAIR={
    'long':lambda L:rrect(L,17,10,46,42,'H',5),
    'bob':lambda L:rrect(L,16,10,47,29,'H',4),
    'pony':lambda L:rrect(L,28,12,35,38,'H',3),
    'bun':lambda L:None,
    'braid':lambda L:rrect(L,29,12,34,44,'H',2),
}
def head_back(c):
    Hd=blank()
    rrect(Hd,18,8,45,31,'S',7)
    rrect(Hd,16,18,19,24,'S',1); rrect(Hd,44,18,47,24,'S',1)
    HAIR[c['hair']](Hd)
    cover={'bald':None,'mohawk':'g'}.get(c['hair'],'H')
    if c['hair']=='bald':
        for y in range(14,29):
            for x in range(18,46):
                if Hd[y][x]=='S' and y>=21+abs(x-31.5)//4-3: Hd[y][x]='H'
    else:
        for y in range(0,27):
            for x in range(18,46):
                if Hd[y][x]=='S': Hd[y][x]=cover
    if c['hair']=='mohawk': rrect(Hd,27,0,36,24,'H',3)
    extra=BACK_HAIR.get(c['hair'])
    if extra: extra(Hd)
    for a in c.get('acc',[]):
        if a in('headphones','cap','beanie'): {'headphones':headphones,'cap':cap,'beanie':beanie}[a](Hd)
    recolor(Hd,0,0,63,10,'W','A') if 'cap' in c.get('acc',[]) else None
    return Hd

def body_back(L,g,c):
    top=c['top']; cx,tT,tB=g['cx'],g['tT'],g['tB']
    arms(L,g,'short' if top in('tshirt','dress') else 'long'); torso(L,g)
    if top=='flannel':
        for y in range(H):
            for x in range(W):
                if L[y][x]=='B' and ((x//3)%2==0 or (y//3)%2==0) and not ((x//3)%2==0 and (y//3)%2==0): L[y][x]='b'
                elif L[y][x]=='B' and (x//3)%2==0 and (y//3)%2==0: L[y][x]='k'
    if top=='dress':
        lt=g['legTop']; bot=lt+9
        for i,y in enumerate(range(tB-3,bot+1)):
            w=g['hw']-1+i//2
            for x in range(cx-w,cx+w): L[y][x]='B'
        for x in range(g['x0'],g['x1']+1): L[tB-3][x]='L' if L[tB-3][x]=='B' else L[tB-3][x]
    if top=='hoodie':
        rrect(L,cx-9,tT-1,cx+8,tT+7,'b',4); rrect(L,cx-7,tT,cx+6,tT+5,'B',3)
    elif top=='turtle':
        rrect(L,cx-6,tT-3,cx+5,tT+2,'B',1)
        for x in range(cx-6,cx+6): L[tT-1][x]='b'; L[tT+1][x]='b'
    else:
        neck(L,g)
        for x in range(cx-6,cx+6): L[tT][x]='b'
    if top=='blazer':
        for y in range(tB-6,tB+1): L[y][cx-1]='b'
    seams(L,g)

def finish(L):
    sh={'S':'s','B':'b','P':'p','D':'d','A':'a','E':'e'}
    A=[r[:] for r in L]
    for y in range(H):
        for x in range(W):
            c0=L[y][x]; r1=L[y][x+1] if x+1<W else '.'; r2=L[y][x+2] if x+2<W else '.'
            if c0 in sh and (r1=='.' or r2=='.' or r1=='K'): A[y][x]=sh[c0]
            if c0=='Q':
                A[y][x]='g' if (r1=='.' or r2=='.') else 'H'
                if any(0<=y+dy2<H and L[y+dy2][x+dx]=='H' for dx,dy2 in ((0,1),(1,0),(-1,0))): A[y][x]='K'
            if c0=='H':
                nb=[L[y+b][x+a] for a,b in ((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+a<W and 0<=y+b<H]
                if r1=='.' or r2=='.' or any(n in 'Ss' for n in nb): A[y][x]='g'
    L=A; O=[r[:] for r in L]
    for y in range(H):
        for x in range(W):
            if L[y][x]=='.':
                for dx,dy2 in ((1,0),(-1,0),(0,1),(0,-1)):
                    xx,yy=x+dx,y+dy2
                    if 0<=xx<W and 0<=yy<H and L[yy][xx]!='.': O[y][x]='K'; break
    return O

HAIRC={'brown':('#5a3a22','#8a6040','#3f2817'),'black':('#1f1a17','#4a3e35','#100c0a'),'blonde':('#e0a23a','#f8d27a','#a8701c'),
 'ginger':('#c0582a','#e8804a','#86391a'),'pink':('#e06a9a','#f5a0c0','#a8456c'),'dbrown':('#3a2618','#64432c','#24160c'),
 'silver':('#a8adb8','#dfe3ea','#767b86'),'blue':('#3a5ec8','#6f90ea','#263f8c'),'gray':('#6e6a66','#9a958f','#4a4643'),'green':('#3aa66a','#7fe0a0','#27774b')}
SKIN=[('#f2c29b','#d99a74'),('#c98e62','#a66e48'),('#f7d6b8','#e0b08e'),('#8d5a3b','#6b4129'),('#e8b48a','#c98f66')]
def two(a,b): return (a,b)
base={'K':'#24182b','M':'#a8504a','W':'#ffffff','R':'#e04848','O':'#2a2a32','o':'#4a4a56','y':'#9aa3b5','C':'#2d6fd6','G':'#8a8f9c',
      'l':'#bfe0f5','T':'#c03838','t':'#8a2424','L':'#ffffff','D':'#f4f4f4','d':'#cfd2da','k':'#24182b','E':'#555a6a','e':'#3d414e','A':'#2a2a32','a':'#4a4a56'}
chars=[
 dict(name='dev_hoodie',build='normal',height='normal',top='hoodie',bottom='pants',hair='short',girl=0,badge=1,
      col=dict(hair='brown',B=('#3b6fd1','#2a4f9a'),P=('#3d5a8a','#2c4268'),skin=0)),
 dict(name='senior_flannel',build='heavy',height='normal',top='flannel',bottom='pants',hair='bald',beard=1,girl=0,acc=['glasses'],
      col=dict(hair='ginger',B=('#c8423a','#8c2a24'),D=('#5c6270','#454a55'),P=('#3d5a8a','#2c4268'),skin=2)),
 dict(name='manager_tie',build='slim',height='tall',top='shirt',bottom='pants',hair='side',girl=0,acc=['glasses'],
      col=dict(hair='black',B=('#cfe3f7','#a4c0dd'),P=('#2e3240','#1f222c'),skin=1)),
 dict(name='designer_dress',build='slim',height='short',top='dress',bottom='dress',hair='bob',girl=1,
      col=dict(hair='pink',B=('#f2c84b','#c99a26'),L=('#ffffff',),skin=2,O=('#c03838','#e06060'))),
 dict(name='ceo_blazer',build='normal',height='tall',top='blazer',bottom='skirt',hair='bun',girl=1,opt=dict(tie=False),
      col=dict(hair='black',B=('#2c2f3a','#1d1f27'),E=('#2c2f3a','#1d1f27'),skin=3,O=('#24182b','#3a2c40'))),
 dict(name='qa_sweater',build='heavy',height='short',top='sweater',bottom='pants',hair='long',girl=1,acc=['glasses'],
      col=dict(hair='dbrown',B=('#3aa66a','#27774b'),L=('#f4f4f4',),P=('#b89a6a','#8f7650'),skin=4)),
 dict(name='devops_turtle',build='slim',height='tall',top='turtle',bottom='pants',hair='pony',girl=1,acc=['headphones'],opt=dict(chain=1),
      col=dict(hair='blonde',B=('#2a2a32','#1c1c22'),P=('#3d5a8a','#2c4268'),A=('#e04848','#a02c2c'),skin=0)),
 dict(name='junior_tshirt',build='slim',height='short',top='tshirt',bottom='shorts',hair='mohawk',girl=0,
      col=dict(hair='blue',B=('#2a2a32','#1c1c22'),L=('#5ce08a',),P=('#6b7a50','#525e3c'),skin=1,O=('#f4f4f4','#c0c4cc'))),
 dict(name='gamer_hoodie',build='heavy',height='normal',top='hoodie',bottom='pants',hair='buzz',girl=0,acc=['headphones'],
      col=dict(hair='blonde',B=('#7b55c7','#56398f'),P=('#2e3240','#1f222c'),A=('#2a2a32','#4a4a56'),skin=4)),
 dict(name='hr_tshirt_skirt',build='normal',height='normal',top='tshirt',bottom='skirt',hair='afro',girl=1,badge=1,
      col=dict(hair='dbrown',B=('#e8893a','#b0621f'),L=('#ffffff',),E=('#3d5a8a','#2c4268'),skin=3,O=('#f4f4f4','#c0c4cc'))),
 dict(name='boss_suit',build='heavy',height='tall',top='blazer',bottom='pants',hair='short',girl=0,beard=1,
      col=dict(hair='silver',B=('#28365c','#1b2540'),P=('#28365c','#1b2540'),skin=0)),
 dict(name='intern_cap',build='normal',height='short',top='hoodie',bottom='pants',hair='short',girl=0,acc=['cap'],
      col=dict(hair='black',B=('#e8c23a','#b8921c'),P=('#3d5a8a','#2c4268'),A=('#d2504a','#9c3530'),skin=3,O=('#f4f4f4','#c0c4cc'))),
 dict(name='analyst_beanie',build='normal',height='normal',top='sweater',bottom='tights',hair='long',girl=1,acc=['beanie'],
      col=dict(hair='ginger',B=('#d2504a','#9c3530'),L=('#f2c84b',),P=('#2a2a32','#1c1c22'),A=('#2fa5a8','#1f7577'),skin=2)),
 dict(name='backend_flannel',build='slim',height='normal',top='flannel',bottom='pants',hair='afro',girl=0,
      col=dict(hair='black',B=('#3aa66a','#27774b'),D=('#2a2a32','#1c1c22'),P=('#3d3a36','#2a2826'),skin=3)),
 dict(name='pm_turtle',build='heavy',height='normal',top='turtle',bottom='skirt',hair='bob',girl=1,acc=['glasses'],
      col=dict(hair='silver',B=('#e07aa8','#ac5480'),E=('#2e3240','#1f222c'),skin=0)),
 dict(name='designer_curly',build='slim',height='normal',top='tshirt',bottom='pants',hair='curly',girl=1,
      col=dict(hair='dbrown',B=('#2fa5a8','#1f7577'),L=('#ffffff',),P=('#3d3a36','#2a2826'),skin=3)),
 dict(name='qa_shirt_glasses',build='normal',height='tall',top='shirt',bottom='pants',hair='side',girl=0,acc=['glasses'],
      col=dict(hair='blonde',B=('#bfe8c8','#94c4a0'),P=('#4a4f60','#35394a'),skin=2)),
 dict(name='devops_beard',build='heavy',height='normal',top='hoodie',bottom='pants',hair='buzz',girl=0,beard=1,acc=['headphones'],
      col=dict(hair='black',B=('#6c7280','#4f5563'),P=('#2e3240','#1f222c'),A=('#3aa66a','#27774b'),skin=1)),
 dict(name='gamedev_twin',build='slim',height='short',top='tshirt',bottom='shorts',hair='twin',girl=1,
      col=dict(hair='blue',B=('#7b55c7','#56398f'),L=('#f2c84b',),P=('#2e3240','#1f222c'),skin=0,O=('#f4f4f4','#c0c4cc'))),
 dict(name='seo_blazer',build='slim',height='normal',top='blazer',bottom='skirt',hair='pony',girl=1,opt=dict(tie=False),
      col=dict(hair='dbrown',B=('#2fa5a8','#1f7577'),E=('#2e3240','#1f222c'),skin=4,O=('#24182b','#3a2c40'))),
 dict(name='frontend_mohawk',build='normal',height='normal',top='turtle',bottom='pants',hair='mohawk',girl=0,
      col=dict(hair='pink',B=('#2a2a32','#1c1c22'),P=('#3d5a8a','#2c4268'),skin=2)),
 dict(name='intern_bob',build='slim',height='short',top='sweater',bottom='tights',hair='bob',girl=1,
      col=dict(hair='blonde',B=('#f2c84b','#c99a26'),L=('#ffffff',),P=('#7b55c7','#56398f'),skin=0)),
 dict(name='lead_bald',build='normal',height='tall',top='turtle',bottom='pants',hair='bald',girl=0,beard=1,acc=['glasses'],opt=dict(chain=1),
      col=dict(hair='gray',B=('#28365c','#1b2540'),P=('#2e3240','#1f222c'),skin=3)),
 dict(name='designer_bun_dress',build='normal',height='normal',top='dress',bottom='dress',hair='bun',girl=1,
      col=dict(hair='ginger',B=('#3aa66a','#27774b'),L=('#f4f4f4',),skin=2,O=('#6b4a2e','#4f3420'))),
 dict(name='backend_long_hoodie',build='slim',height='tall',top='hoodie',bottom='pants',hair='long',girl=0,
      col=dict(hair='black',B=('#c8423a','#8c2a24'),P=('#2e3240','#1f222c'),skin=4)),
 dict(name='manager_shirt',build='normal',height='normal',top='shirt',bottom='skirt',hair='short',girl=1,
      col=dict(hair='black',B=('#f4f4f4','#c9ced8'),E=('#3a3a44','#2a2a32'),skin=1,O=('#24182b','#3a2c40'))),
 dict(name='gamedev_cap',build='heavy',height='normal',top='flannel',bottom='pants',hair='short',girl=0,acc=['cap'],
      col=dict(hair='dbrown',B=('#3b6fd1','#2a4f9a'),D=('#f4f4f4','#c9ced8'),P=('#3d3a36','#2a2826'),A=('#e8893a','#b0621f'),skin=0)),
 dict(name='frontend_curly_glasses',build='normal',height='tall',top='tshirt',bottom='pants',hair='curly',girl=0,acc=['glasses'],
      col=dict(hair='ginger',B=('#3aa66a','#27774b'),L=('#ffffff',),P=('#3d5a8a','#2c4268'),skin=2)),
 dict(name='qa_afro_hoodie',build='normal',height='short',top='hoodie',bottom='pants',hair='afro',girl=1,acc=['headphones'],
      col=dict(hair='black',B=('#e8893a','#b0621f'),P=('#2e3240','#1f222c'),A=('#f4f4f4','#c0c4cc'),skin=3)),
 dict(name='seo_beanie',build='slim',height='short',top='tshirt',bottom='shorts',hair='short',girl=0,acc=['beanie'],
      col=dict(hair='brown',B=('#d2504a','#9c3530'),L=('#f2c84b',),P=('#6b7a50','#525e3c'),A=('#3b6fd1','#2a4f9a'),skin=4,O=('#f4f4f4','#c0c4cc'))),
 dict(name='frontend_spiky',build='slim',height='normal',top='polo',bottom='pants',hair='spiky',girl=0,
      col=dict(hair='blonde',B=('#3b6fd1','#2a4f9a'),L=('#f4f4f4',),P=('#3d3a36','#2a2826'),skin=0)),
 dict(name='designer_braid',build='slim',height='normal',top='sweater',bottom='skirt',hair='braid',girl=1,
      col=dict(hair='ginger',B=('#f2b8cc','#c98aa0'),L=('#ffffff',),E=('#3a3a44','#2a2a32'),skin=0,O=('#6b4a2e','#4f3420'))),
 dict(name='backend_polo',build='heavy',height='normal',top='polo',bottom='pants',hair='side',girl=0,acc=['glasses'],
      col=dict(hair='dbrown',B=('#3aa66a','#27774b'),L=('#f4f4f4',),P=('#2e3240','#1f222c'),skin=1)),
 dict(name='qa_braid_hoodie',build='normal',height='short',top='hoodie',bottom='pants',hair='braid',girl=1,
      col=dict(hair='black',B=('#2fa5a8','#1f7577'),P=('#3d5a8a','#2c4268'),skin=3)),
 dict(name='devops_spiky',build='normal',height='tall',top='turtle',bottom='pants',hair='spiky',girl=0,acc=['headphones'],
      col=dict(hair='black',B=('#6b4a2e','#4f3420'),P=('#2e3240','#1f222c'),A=('#2a2a32','#4a4a56'),skin=4)),
 dict(name='manager_bun_blazer',build='normal',height='tall',top='blazer',bottom='pants',hair='bun',girl=1,opt=dict(tie=False),
      col=dict(hair='blonde',B=('#7a2f45','#55202f'),P=('#2e3240','#1f222c'),skin=2)),
 dict(name='gamedev_curly_hoodie',build='heavy',height='short',top='hoodie',bottom='shorts',hair='curly',girl=0,acc=['headphones'],
      col=dict(hair='black',B=('#e8c23a','#b8921c'),P=('#3d5a8a','#2c4268'),A=('#d2504a','#9c3530'),skin=3,O=('#f4f4f4','#c0c4cc'))),
 dict(name='seo_glasses_polo',build='slim',height='tall',top='polo',bottom='skirt',hair='long',girl=1,acc=['glasses'],
      col=dict(hair='brown',B=('#e8893a','#b0621f'),L=('#f4f4f4',),E=('#2e3240','#1f222c'),skin=4,O=('#24182b','#3a2c40'))),
 dict(name='intern_spiky_tshirt',build='slim',height='short',top='tshirt',bottom='shorts',hair='spiky',girl=0,
      col=dict(hair='ginger',B=('#7b55c7','#56398f'),L=('#5ce08a',),P=('#3d3a36','#2a2826'),skin=2,O=('#e04848','#a02c2c'))),
 dict(name='lead_silver_bob',build='slim',height='tall',top='blazer',bottom='skirt',hair='bob',girl=1,acc=['glasses'],opt=dict(tie=False),
      col=dict(hair='silver',B=('#2c2f3a','#1d1f27'),E=('#2c2f3a','#1d1f27'),skin=1,O=('#24182b','#3a2c40'))),
 dict(name='backend_beard_flannel',build='heavy',height='tall',top='flannel',bottom='pants',hair='short',girl=0,beard=1,
      col=dict(hair='brown',B=('#2a4f9a','#1b3570'),D=('#2a2a32','#1c1c22'),P=('#3d5a8a','#2c4268'),skin=0)),
 dict(name='designer_twin_dress',build='slim',height='short',top='dress',bottom='dress',hair='twin',girl=1,
      col=dict(hair='pink',B=('#7fb2ff','#4f82d0'),L=('#ffffff',),skin=0,O=('#f4f4f4','#c0c4cc'))),
 dict(name='qa_cap_polo',build='normal',height='normal',top='polo',bottom='pants',hair='buzz',girl=0,acc=['cap'],
      col=dict(hair='black',B=('#f4f4f4','#c9ced8'),L=('#3b6fd1',),P=('#2e3240','#1f222c'),A=('#3aa66a','#27774b'),skin=3)),
 dict(name='devops_pony_hoodie',build='slim',height='normal',top='hoodie',bottom='tights',hair='pony',girl=1,acc=['headphones'],
      col=dict(hair='black',B=('#2a2a32','#1c1c22'),P=('#2a2a32','#1c1c22'),A=('#5ce08a','#3aa66a'),skin=1)),
 dict(name='manager_afro_shirt',build='normal',height='tall',top='shirt',bottom='pants',hair='afro',girl=0,
      col=dict(hair='dbrown',B=('#cfe3f7','#a4c0dd'),P=('#3d3a36','#2a2826'),skin=3)),
 dict(name='gamedev_mohawk_flannel',build='slim',height='normal',top='flannel',bottom='pants',hair='mohawk',girl=1,
      col=dict(hair='green',B=('#7b55c7','#56398f'),D=('#2a2a32','#1c1c22'),P=('#2e3240','#1f222c'),skin=0)),
 dict(name='seo_curly_sweater',build='normal',height='normal',top='sweater',bottom='pants',hair='curly',girl=1,acc=['glasses'],
      col=dict(hair='blonde',B=('#3aa66a','#27774b'),L=('#f2c84b',),P=('#b89a6a','#8f7650'),skin=4)),
 dict(name='frontend_beanie_hoodie',build='normal',height='tall',top='hoodie',bottom='pants',hair='long',girl=1,acc=['beanie'],
      col=dict(hair='dbrown',B=('#e07aa8','#ac5480'),P=('#3d5a8a','#2c4268'),A=('#2a2a32','#4a4a56'),skin=1)),
 dict(name='intern_braid_tshirt',build='slim',height='short',top='tshirt',bottom='skirt',hair='braid',girl=1,
      col=dict(hair='blonde',B=('#3aa66a','#27774b'),L=('#ffffff',),E=('#3d5a8a','#2c4268'),skin=2,O=('#f4f4f4','#c0c4cc'))),
 dict(name='lead_beard_shirt',build='normal',height='tall',top='shirt',bottom='pants',hair='side',girl=0,beard=1,acc=['glasses'],
      col=dict(hair='gray',B=('#f4f4f4','#c9ced8'),P=('#28365c','#1b2540'),skin=4)),
]
import random as _random

CROWD_COUNT=100
CROWD_SEED=2026
TOPS_COLORS=[('#3b6fd1','#2a4f9a'),('#c8423a','#8c2a24'),('#3aa66a','#27774b'),('#e8c23a','#b8921c'),('#7b55c7','#56398f'),
 ('#e8893a','#b0621f'),('#2fa5a8','#1f7577'),('#e07aa8','#ac5480'),('#2a2a32','#1c1c22'),('#f4f4f4','#c9ced8'),
 ('#6c7280','#4f5563'),('#28365c','#1b2540'),('#6b4a2e','#4f3420'),('#9cc8ea','#6f9cc0'),('#bfe8c8','#94c4a0'),('#f2b8cc','#c98aa0')]
BOTTOM_COLORS=[('#3d5a8a','#2c4268'),('#2e3240','#1f222c'),('#3d3a36','#2a2826'),('#6b7a50','#525e3c'),('#b89a6a','#8f7650'),
 ('#28365c','#1b2540'),('#2a2a32','#1c1c22')]
ACCENTS=['#ffffff','#f2c84b','#5ce08a','#7fb2ff','#e06a9a','#f4f4f4']
ACC_COLORS=[('#2a2a32','#4a4a56'),('#e04848','#a02c2c'),('#3b6fd1','#2a4f9a'),('#3aa66a','#27774b'),('#e8893a','#b0621f'),('#f4f4f4','#c0c4cc')]
SHOES=[None,None,('#f4f4f4','#c0c4cc'),('#24182b','#3a2c40'),('#6b4a2e','#4f3420'),('#e04848','#a02c2c')]
NATURAL_HAIR=['brown','black','blonde','dbrown','ginger','gray','silver']
FUN_HAIR=['pink','blue','green']
GIRL_HAIR=['long','bob','bun','pony','curly','twin','braid','afro','short','side']
BOY_HAIR=['short','buzz','bald','side','afro','mohawk','curly','spiky','long']
NO_HAT={'twin','bun','mohawk','afro','pony'}


def crowd(count=CROWD_COUNT, seed=CROWD_SEED):
    rnd=_random.Random(seed)
    seen={(c['hair'],c['col']['hair'],c['top'],c['col']['B'],c['col']['skin']) for c in chars}
    result=[]
    while len(result)<count:
        girl=rnd.random()<0.5
        hair=rnd.choice(GIRL_HAIR if girl else BOY_HAIR)
        hair_color=rnd.choice(FUN_HAIR) if rnd.random()<0.12 else rnd.choice(NATURAL_HAIR)
        top=rnd.choice(['hoodie','shirt','tshirt','blazer','sweater','flannel','turtle','polo']+(['dress'] if girl else []))
        bottom='dress' if top=='dress' else rnd.choice(['pants','pants','skirt','tights','shorts'] if girl else ['pants','pants','pants','shorts'])
        skin=rnd.randrange(len(SKIN))
        body=rnd.choice(TOPS_COLORS)
        key=(hair,hair_color,top,body,skin)
        if key in seen:
            continue
        seen.add(key)
        acc=[]
        roll=rnd.random()
        if roll<0.25: acc.append('glasses')
        if rnd.random()<0.14: acc.append('headphones')
        elif hair not in NO_HAT and hair!='bald' and rnd.random()<0.16: acc.append(rnd.choice(['cap','beanie']))
        col=dict(hair=hair_color,B=body,skin=skin)
        if top=='flannel': col['D']=rnd.choice(TOPS_COLORS)
        if top in('tshirt','sweater','polo','dress'): col['L']=(rnd.choice(ACCENTS),)
        if bottom in('pants','shorts','tights'): col['P']=rnd.choice(BOTTOM_COLORS)
        if bottom=='skirt': col['E']=rnd.choice(BOTTOM_COLORS)
        if any(a in acc for a in ('headphones','cap','beanie')): col['A']=rnd.choice(ACC_COLORS)
        shoes=rnd.choice(SHOES)
        if shoes: col['O']=shoes
        c=dict(name=f'crowd_{len(result)+1:03d}_{top}',build=rnd.choice(['slim','normal','normal','heavy']),
               height=rnd.choice(['short','normal','normal','tall']),top=top,bottom=bottom,hair=hair,girl=int(girl),
               acc=acc,col=col)
        if not girl and hair!='long' and rnd.random()<0.22: c['beard']=1
        if top=='blazer': c['opt']=dict(tie=(not girl) and rnd.random()<0.6)
        if top=='turtle' and rnd.random()<0.3: c['opt']=dict(chain=1)
        if top=='hoodie' and rnd.random()<0.2: c['badge']=1
        result.append(c)
    return result


chars=chars+crowd()

def hexc(h): return tuple(int(h[i:i+2],16) for i in (1,3,5))+(255,)
def palette(c):
    p=dict(base); cc=c['col']
    p['H'],p['h'],p['g']=HAIRC[cc['hair']]; p['S'],p['s']=SKIN[cc['skin']]
    for k in ('B','P','D','E','A'):
        if k in cc: p[k],p[k.lower()]=cc[k]
    if k:=cc.get('L'): p['L']=k[0]
    if 'O' in cc: p['O'],p['o']=cc['O']
    if 'P' not in cc: p['P'],p['p']=('#3a3f4f','#2a2e3a')
    if c['top']=='flannel': p['k']=p['B']; p['B'],p['b'],p['k']=p['B'],p['b'],'#24182b'
    return p

def paint(im,L,p,ox=0):
    for y in range(H):
        for x in range(W):
            if L[y][x]!='.': im.putpixel((ox+x,y),hexc(p[L[y][x]]))

def file_stem(i,c): return f'avatar_{i+1:02d}_{c["name"]}'

BOSS=dict(name='boss',build='normal',height='normal',top='blazer',bottom='pants',hair='side',girl=0,opt=dict(tie=True),
      col=dict(hair='dbrown',B=('#3a2f5c','#2a2142'),P=('#2e3240','#1f222c'),skin=0))


def main():
    OUT_DIR.mkdir(parents=True,exist_ok=True)
    boss=Image.new('RGBA',(64,64),(0,0,0,0))
    paint(boss,render(BOSS),palette(BOSS))
    boss.save(OUT_DIR/'avatar_boss.png')
    for i,c in enumerate(chars[:AVATAR_COUNT]):
        im=Image.new('RGBA',(64,64),(0,0,0,0))
        paint(im,render(c),palette(c))
        im.save(OUT_DIR/f'{file_stem(i,c)}.png')
    print(f'done: {AVATAR_COUNT} avatars -> {OUT_DIR}')

if __name__=='__main__': main()

10 REM COLORIAGE DE NOEL : fleches ou manette pour bouger, ESPACE ou FEU pour colorier
12 REM S : sauver l'image (CPC)   N : nouveau dessin   clic dans le cadre : ecrire un message
13 REM L'image vient de NOEL.CMP (faite par noeldess.bas avec PACK) : UNPACK l'affiche d'un coup
14 DIM M$(6):P$="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,!?'-:"
16 DEFSPR 1,"E....","EE...","EEE..","EEEE.","EEEEE","EEE..","E.EE.","...EE"
20 MODE 0:BORDER 13:GOSUB 6000
40 UNPACK "NOEL.CMP":C=1:REM l'image : contours, palette, cadre et ligne du bas
60 XP=40:YP=100:F=1:V=0:SPRITE 1,XP,YP
100 REM ===== La boucle : lire la manette et le clavier =====
110 FRAME:J=JOY(0)
120 IF INKEY(0)>=0 THEN J=J OR 1
125 IF INKEY(2)>=0 THEN J=J OR 2
130 IF INKEY(8)>=0 THEN J=J OR 4
135 IF INKEY(1)>=0 THEN J=J OR 8
140 IF INKEY(47)>=0 THEN J=J OR 16
150 IF (J AND 15)=0 THEN V=0:GOTO 190
160 V=V+1:S=1-(V>12)-(V>30):REM plus on garde appuye, plus il va vite
170 IF J AND 4 THEN XP=XP-S
172 IF J AND 8 THEN XP=XP+S
174 IF J AND 1 THEN YP=YP-2*S
176 IF J AND 2 THEN YP=YP+2*S
180 XP=CLAMP(XP,0,155):YP=CLAMP(YP,0,190):SPRITE 1,XP,YP
190 IF (J AND 16)=0 THEN F=0:GOTO 200
195 IF F=0 THEN F=1:GOSUB 7000
200 IF INKEY(60)>=0 THEN GOSUB 7500
210 IF INKEY(46)>=0 THEN SPRITE 1:GOTO 20
220 GOTO 110
6000 REM ===== Les encres : 0 a 12 pour colorier, 14 le pointeur (clignote), 15 les contours =====
6010 RESTORE 6030:FOR I=0 TO 12:READ K:INK I,K:NEXT
6020 INK 14,6,24:INK 15,0:RETURN
6030 DATA 26,6,3,15,24,18,9,20,2,1,8,16,13
6200 REM La ligne du bas (34 petits caracteres) : les touches a utiliser
6210 GRAPHICS PEN 15:BLOC 0,192,136,8,0:TYPO H$;:RETURN
7000 REM ===== Un clic (ESPACE ou FEU) =====
7010 SPRITE 1:REM on cache le pointeur : il ne doit jamais etre colorie
7020 IF YP>=184 THEN GOSUB 7100:GOTO 7060
7030 IF XP>=76 AND XP<=148 AND YP>=21 AND YP<=73 THEN GOSUB 7200:GOTO 7060
7040 T=TEST(XP*4,398-YP*2)
7050 IF T<>15 AND T<>14 AND T<>C THEN MOVE XP*4,398-YP*2:PAINT C
7060 SPRITE 1,XP,YP:RETURN
7100 REM Choisir une couleur dans la palette
7110 I=(XP-2)ç10:IF XP<2 OR I>12 THEN RETURN
7120 IF (XP-2) MOD 10>8 THEN RETURN
7130 C=I:BOX 136,185,157,198,15,C:SOUND 1,100,5,12:RETURN
7200 REM Le message : le cadre s'efface (couleur choisie), puis 6 lignes de 17 lettres au plus ; une ligne vide finit
7205 REM (le bloc fait 18 petits caracteres : 17 lettres et le curseur ; il touche le bord droit, redessine a la fin)
7210 BOX 76,21,148,73,C,C
7215 H$="ENTREE=LIGNE SUIV. LIGNE VIDE=FIN":GOSUB 6200
7220 GRAPHICS PEN 15:BLOC 78,24,72,48,C
7230 CLEAR INPUT:FOR L=1 TO 6:M$(L)="":NEXT:REM les touches deja tapees sont oubliees
7235 L=1:WHILE L<=6:ACCEPT TYPO P$,17,"",M$(L):IF M$(L)="" THEN L=7 ELSE L=L+1
7238 WEND:REM une ligne vide finit le message
7240 BLOC 78,24,72,48,C:REM on efface la saisie et on recrit chaque ligne au milieu
7250 FOR L=1 TO 6:N=LEN(M$(L)):TYPO M$(L),MIN((72-N*4)ç2,72-((N+1)ç2)*8),(L-1)*8;:NEXT:REM au milieu, sans depasser a droite
7252 BOX 75,20,149,74,15:REM le bord droit du cadre, efface par le bloc
7255 H$="ESPACE=COLORIER S=SAUVER N=NOUVEAU":GOSUB 6200
7260 RETURN
7500 REM ===== S : sauver l'image (sur la cartouche GX4000, rien ne se passe) =====
7510 SPRITE 1:SAVE "DESSIN",B,&C000,&4000:SPRITE 1,XP,YP
7520 SOUND 1,50,20,12:WHILE INKEY(60)>=0:WEND:RETURN

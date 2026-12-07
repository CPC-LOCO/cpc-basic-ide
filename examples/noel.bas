10 REM COLORIAGE DE NOEL : fleches ou manette pour bouger, ESPACE ou FEU pour colorier
12 REM S : sauver l'image (CPC)   N : nouveau dessin   clic dans le cadre : ecrire un message
14 DIM M$(6):P$="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,!?'-:"
16 DEFSPR 1,"E....","EE...","EEE..","EEEE.","EEEEE","EEE..","E.EE.","...EE"
20 MODE 0:BORDER 13:GOSUB 6000
40 RESTORE:GOSUB 1000:GOSUB 2000:GOSUB 3000:GOSUB 4000:GOSUB 6100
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
500 REM Un trait du point (X,Y) au point (X2,Y2), en points du MODE 0 (y depuis le haut)
510 MOVE X*4,398-Y*2:DRAW X2*4,398-Y2*2,15
520 RETURN
600 REM Du point (X,Y), avancer de D jusqu'au contour (encre 15) : rien ne deborde
610 FOR K=1 TO 8:X=X+D
620 IF TEST(X*4,398-Y*2)=15 THEN K=8 ELSE PLOT X*4,398-Y*2,15
630 NEXT
640 RETURN
700 REM Effacer (encre 0) le rectangle X..X2, Y..Y2 : ce qui est derriere disparait
705 FOR YY=Y TO Y2:MOVE X*4,398-YY*2:DRAW X2*4,398-YY*2,0:NEXT
708 RETURN
710 REM Effacer une aile de noeud : eventail depuis (X,Y) vers la colonne X2, de Y2 a Y3
715 FOR YY=Y2 TO Y3:MOVE X*4,398-Y*2:DRAW X2*4,398-YY*2,0:NEXT
718 RETURN
1000 REM ===== Le sapin decore : 4 etages, pied court (cadeaux devant) =====
1010 READ X,Y:X0=X:Y0=Y
1020 FOR I=1 TO 14:READ X2,Y2:GOSUB 500:X=X2:Y=Y2:NEXT
1030 X2=X0:Y2=Y0:GOSUB 500
1040 DATA 37,36,49,60,44,60,55,90,49,90,60,126,54,126,65,168,9,168,20,126,14,126,25,90,19,90,30,60,25,60
1050 BOX 32,168,42,180,15
1060 STAR 37,25,5,11,5,15
1070 FOR I=1 TO 6:READ X,Y,X2,Y2:GOSUB 500
1080 D=-1:GOSUB 600:X=X2:Y=Y2:D=1:GOSUB 600:NEXT
1090 DATA 29,66,45,74,27,71,47,79,24,100,50,108,23,105,52,113,19,136,55,146,18,141,57,151
1100 FOR I=1 TO 7:READ X,Y:CIRCLE X,Y,5,15:NEXT
1110 DATA 37,52,30,86,44,86,24,120,37,120,50,120,35,157
1120 RETURN
2000 REM ===== Les cadeaux : 3 tailles (valides le 5 dec. 2026) =====
2010 FOR J=1 TO 3:READ PX,PY,PW,PH:GOSUB 2100:NEXT
2020 DATA 5,182,18,16,45,182,26,24,75,182,12,12
2030 RETURN
2100 REM Un cadeau : gauche PX, bas PY, largeur PW, hauteur PH (points du MODE 0)
2105 X=PX:Y=PY-PH:X2=PX+PW:Y2=PY:GOSUB 700:X=PX-1:Y=PY-PH-5:X2=PX+PW+1:Y2=PY-PH:GOSUB 700:REM le cadeau passe devant
2110 BOX PX,PY-PH,PX+PW,PY,15:REM la boite
2120 YL=PY-PH-5:BOX PX-1,YL,PX+PW+1,PY-PH,15:REM le couvercle
2130 CX=PX+PWç2:BOX CX-2,YL,CX+2,PY,15:REM le ruban
2140 GOSUB 2200:REM le noeud
2180 RETURN
2200 REM Un noeud pose sur la ligne YL, centre CX : deux ailes et le centre
2205 X=CX-2:Y=YL-4:X2=CX-7:Y2=YL-9:Y3=YL-2:GOSUB 710:X=CX+2:X2=CX+7:GOSUB 710:X=CX-2:Y=YL-7:X2=CX+2:Y2=YL-1:GOSUB 700
2210 X=CX-2:Y=YL-4:X2=CX-8:Y2=YL-10:GOSUB 500:X=X2:Y=Y2:X2=CX-8:Y2=YL-1:GOSUB 500:X=X2:Y=Y2:X2=CX-2:Y2=YL-4:GOSUB 500
2220 X=CX+2:Y=YL-4:X2=CX+8:Y2=YL-10:GOSUB 500:X=X2:Y=Y2:X2=CX+8:Y2=YL-1:GOSUB 500:X=X2:Y=Y2:X2=CX+2:Y2=YL-4:GOSUB 500
2230 BOX CX-2,YL-7,CX+2,YL-1,15
2240 RETURN
3000 REM ===== La cheminee, le feu, les bougies et un petit cadeau (valides le 5 dec. 2026) =====
3010 BOX 89,174,155,182,15:REM le socle
3020 BOX 93,117,150,174,15:REM le corps
3030 BOX 88,110,155,117,15:REM la tablette
3040 REM les piliers : deux traits de haut en bas, et deux pierres sur chacun
3050 X=101:Y=117:X2=101:Y2=174:GOSUB 500:X=142:X2=142:GOSUB 500
3060 FOR I=1 TO 2:READ Y:X=93:X2=101:Y2=Y:GOSUB 500:X=142:X2=150:GOSUB 500:NEXT
3070 DATA 136,155
3080 REM l'ouverture : les piliers sont ses cotes ; en haut, une voute en arc
3100 X=101:Y=142:FOR I=1 TO 9:READ X2,Y2:GOSUB 500:X=X2:Y=Y2:NEXT
3105 DATA 101,140,104,135,108,131,114,129,122,128,129,129,135,131,139,135,142,140
3110 X2=142:Y2=142:GOSUB 500
3120 REM la buche et les flammes (une grande, une petite dedans)
3130 BOX 108,166,135,172,15
3140 READ X,Y:X0=X:Y0=Y:FOR I=1 TO 6:READ X2,Y2:GOSUB 500:X=X2:Y=Y2:NEXT:X2=X0:Y2=Y0:GOSUB 500
3150 DATA 110,166,113,154,116,159,121,146,126,159,130,152,133,166
3160 X=116:Y=166:X2=121:Y2=156:GOSUB 500:X=X2:Y=Y2:X2=126:Y2=166:GOSUB 500
3170 REM deux bougies, et leur flamme (un losange)
3180 BOX 96,94,102,110,15:BOX 106,100,112,110,15
3190 FOR J=1 TO 2:READ CX,YT
3195 X=CX:Y=YT-9:X2=CX+2:Y2=YT-4:GOSUB 500:X=X2:Y=Y2:X2=CX:Y2=YT-1:GOSUB 500:X=X2:Y=Y2:X2=CX-2:Y2=YT-4:GOSUB 500:X=X2:Y=Y2:X2=CX:Y2=YT-9:GOSUB 500:NEXT
3200 DATA 99,94,109,100
3210 REM un petit cadeau sur la tablette, a la place du houx
3220 PX=127:PY=110:PW=14:PH=10:GOSUB 2100
3230 RETURN
4000 REM ===== Le cadre du message, avec un noeud en haut =====
4010 BOX 69,14,155,80,15:BOX 75,20,149,74,15:REM agrandi d'un octet a gauche : les lettres ne touchent plus le bord
4020 CX=113:YL=14:GOSUB 2200
4030 REM au debut, le cadre dit quoi faire
4040 GRAPHICS PEN 15:BLOC 82,24,64,48,0
4050 TYPO "   Cliquez ici",0,8;:TYPO "  pour ecrire",0,16;:TYPO "  votre message",0,24;
4060 RETURN
6000 REM ===== Les encres : 0 a 12 pour colorier, 14 le pointeur (clignote), 15 les contours =====
6010 RESTORE 6030:FOR I=0 TO 12:READ K:INK I,K:NEXT
6020 INK 14,6,24:INK 15,0:RETURN
6030 DATA 26,6,3,15,24,18,9,20,2,1,8,16,13
6100 REM ===== La palette en bas : 13 couleurs, la couleur choisie en grand, et dessous les touches =====
6110 X=0:Y=183:X2=159:Y2=183:GOSUB 500
6120 FOR I=0 TO 12:BOX 2+I*10,185,10+I*10,190,15,I:NEXT
6130 C=1:BOX 136,185,157,198,15,C
6140 H$="ESPACE=COLORIER S=SAUVER N=NOUVEAU":GOSUB 6200:RETURN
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

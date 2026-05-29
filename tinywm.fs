require xlib.fs

variable dpy
variable drw
variable xdiff
variable ydiff
create attr 136 ALLOT
attr 136 ERASE
create start 96 ALLOT
start 96 ERASE
create eve 192 ALLOT
eve 192 ERASE

start 48 + constant start.subwindow
start 72 + constant start.x_root
start 76 + constant start.y_root
start 84 + constant start.button
eve   0  + constant eve.type
eve   0  + constant eve.xbutton
eve   48 + constant eve.xkey.subwindow
eve   48 + constant eve.xbutton.subwindow
eve   72 + constant eve.xbutton.x_root
eve   76 + constant eve.xbutton.y_root
attr  0  + constant attr.x
attr  4  + constant attr.y
attr  8  + constant attr.width
attr  12 + constant attr.height

: main

    0 XOpenDisplay dup dpy ! 0 = if 1 bye then

    dpy @ DefaultRootWindow drw !
    
    s\" 1\0" drop XStringToKeysym
    dpy @ swap XKeysymToKeycode
    
    dpy @ swap Mod1Mask drw @ 1 GrabModeAsync GrabModeAsync XGrabKey drop

    dpy @ 1 Mod1Mask drw @ 1 ButtonPressMask ButtonReleaseMask or PointerMotionMask
    or GrabModeAsync GrabModeAsync None None XGrabButton drop

    dpy @ 3 Mod1Mask drw @ 1 ButtonPressMask ButtonReleaseMask or PointerMotionMask
    or GrabModeAsync GrabModeAsync None None XGrabButton drop
   
    None start.subwindow !
    begin
	dpy @ eve XNextEvent drop
	eve.type l@ KeyPress = eve.xkey.subwindow @ None <> and if
	    dpy @ eve.xkey.subwindow @ XRaiseWindow drop
	else
	    eve.type l@ ButtonPress = eve.xbutton.subwindow @ None <> and if
		dpy @ eve.xbutton.subwindow @ attr XGetWindowAttributes drop
		eve.xbutton start 96 move
	    else
		eve.type l@ MotionNotify = start.subwindow @ None <> and if
		    eve.xbutton.x_root l@ start.x_root l@ - xdiff !
		    eve.xbutton.y_root l@ start.y_root l@ - ydiff !
		    dpy @ start.subwindow @
		    attr.x l@ start.button l@ 1 = if xdiff l@ + then
		    attr.y l@ start.button l@ 1 = if ydiff l@ + then
		    1 attr.width l@ start.button l@ 3 = if xdiff l@ + then max
		    1 attr.height l@ start.button l@ 3 = if ydiff l@ + then max
		    XMoveResizeWindow
		else
		    eve.type l@ ButtonRelease = if None start.subwindow ! then
		then
	    then
	then
    again
;

main
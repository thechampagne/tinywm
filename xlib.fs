c-library xlib

s" X11" add-lib
\c #include <X11/Xlib.h>

0 constant None
2 constant KeyPress
8 constant Mod1Mask
1 constant GrabModeAsync	
4 constant ButtonPress
6 constant MotionNotify
5 constant ButtonRelease
4 constant ButtonPressMask
8 constant ButtonReleaseMask
64 constant PointerMotionMask

c-function XOpenDisplay XOpenDisplay a -- a
c-function XKeysymToKeycode XKeysymToKeycode a n -- n
c-function XStringToKeysym XStringToKeysym a -- n
c-function XGrabKey XGrabKey a n n n n n n -- n
c-function XGrabButton XGrabButton a n n n n n n n n n -- n
c-function DefaultRootWindow DefaultRootWindow a -- n
c-function XNextEvent XNextEvent a a -- n
c-function XRaiseWindow XRaiseWindow a n -- n
c-function XGetWindowAttributes XGetWindowAttributes a n a -- n
c-function XMoveResizeWindow XMoveResizeWindow a n n n n n -- void

end-c-library
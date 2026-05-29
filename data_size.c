#include <stdio.h>
#include <X11/Xlib.h>

int main() {
    XWindowAttributes attr;
    XButtonEvent start;
    XEvent eve;
    printf("%ld constant None\n", None);
    printf("%d constant KeyPress\n", KeyPress);
    printf("%d constant Mod1Mask\n", Mod1Mask);
    printf("%d constant GrabModeAsync\n", GrabModeAsync);
    printf("%d constant ButtonPress\n", ButtonPress);
    printf("%d constant MotionNotify\n", MotionNotify);
    printf("%d constant ButtonRelease\n", ButtonRelease);
    printf("%ld constant ButtonPressMask\n", ButtonPressMask);
    printf("%ld constant ButtonReleaseMask\n", ButtonReleaseMask);
    printf("%ld constant PointerMotionMask\n\n", PointerMotionMask);
    printf("create attr %zu ALLOT\n", sizeof(attr));
    printf("attr %zu ERASE\n", sizeof(attr));
    printf("create start %zu ALLOT\n", sizeof(start));
    printf("start %zu ERASE\n", sizeof(start));
    printf("create eve %zu ALLOT\n", sizeof(eve));
    printf("eve %zu ERASE\n\n", sizeof(eve));
    printf("start %ld + constant start.subwindow\n", offsetof(XButtonEvent, subwindow));
    printf("start %ld + constant start.x_root\n", offsetof(XButtonEvent, x_root));
    printf("start %ld + constant start.y_root\n", offsetof(XButtonEvent, y_root));
    printf("start %ld + constant start.button\n", offsetof(XButtonEvent, button));
    printf("eve %ld + constant eve.type\n", offsetof(XEvent, type));
    printf("eve %ld + constant eve.xbutton\n", offsetof(XEvent, xbutton));
    printf("eve %ld + constant eve.xkey.subwindow\n", offsetof(XEvent, xkey.subwindow));
    printf("eve %ld + constant eve.xbutton.subwindow\n", offsetof(XEvent, xbutton.subwindow));
    
    printf("eve %ld + constant eve.xbutton.x_root\n", offsetof(XEvent, xbutton.x_root));
    
    printf("eve %ld + constant eve.xbutton.y_root\n", offsetof(XEvent, xbutton.y_root));
    printf("attr %ld + constant attr.x\n", offsetof(XWindowAttributes, x));
    printf("attr %ld + constant attr.y\n", offsetof(XWindowAttributes, y));
    printf("attr %ld + constant attr.width\n", offsetof(XWindowAttributes, width));
    printf("attr %ld + constant attr.height\n", offsetof(XWindowAttributes, height));
    return 0;
}

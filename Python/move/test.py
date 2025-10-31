from pynput.keyboard import Key, Listener
import threading
import sys

def on_press(key):
    global pause
    if str(format(key))[1]=='`':
        sys.exit()

def fun():
    print("Hello")

threading.Thread(target=fun).start()

with Listener(
        on_press=on_press) as listener:
    listener.join()
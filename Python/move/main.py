import pyautogui
import random
import time
import sys

screen_width, screen_height = pyautogui.size()  # Get screen dimensions


while True:  # Move 20 times
    x = random.randint(0, screen_width)
    y = random.randint(0, screen_height)
    pyautogui.moveTo(x, y, duration=0.5)  # Move to a random position
    time.sleep(1)
        
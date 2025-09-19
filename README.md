#Description
A cute game for babies. Each 'card' in the cards folder should be a set of files that all have the same name, like so:
```
baby.jpg
baby.mp3
baby.0.mp3
baby.1.mp3
baby.2.mp3
baby.3.mp3
baby.4.mp3
baby.mp4
```

The application is very much hard-coded to look for that exact set of file names, as that covers what I needed for my kiddo. The code functions like so:

Application listens for the hotkeys ctrl+num pad 7 and ctrl+num pad 8. They're registered with Windows so the app doesn't have to have focus. If 7 is pressed, the picture
specified appears for 3 seconds then disappears. If 8 is pressed while the picture is visible, a matching video plays. 
Each 7 pressed while the picture or video is up causes one of the 6 audio files to play.


# Weird Hotkeys
The hotkeys are strange, but there's a reason. I have a keyboard with giant buttons for my kid to press, so I mapped to that. You can of course swap it to track left/right click, gamepad button presses, whatever you imagine.

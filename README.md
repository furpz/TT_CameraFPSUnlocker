# Smooth Camera
## WHAT IT DOES
Makes the camera smooth at 60hz+ by actually matching the framerate the game is running at!

<p align="center">
  <img src="https://i.imgur.com/Uca4Vla.gif" alt="Preview"/>
</p>

## HOW IT WORKS
I essentially moved the camera logic in TankManager from FixedUpdate to Update, and enabled rigidbody interpolation on the tech.
An issue that arises from interpolation is how moving and shooting can cause projectiles to collide with your tech. This was fixed by offsetting projectile origins by one physics frame ahead of the tech. 

## NOTICE
If you notice any issues with my coding style or other things, please let me know! This is my first time doing stuff with harmony.

[Steam workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3728845865)

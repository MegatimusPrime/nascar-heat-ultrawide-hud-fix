# Ultrawide HUD Fix for NASCAR HEAT 5

Playing racing games on triple-monitor or ultrawide setups is an amazing experience, but many titles — including recent ones, not just classics — don’t properly handle extreme horizontal resolutions.
Unfortunately, NASCAR HEAT 5 is one of such titles.  Most In-Race HUD items are placed at the far edges of the display, you are practically force to turn your head almost 90° just to check the tire status or the lap info.

## 🔧 What this mod does

This mod moves HUD elements back into a desired safe zone (16:9 by default).
On a triple-monitor setup (e.g., 5760×1080), HUD elements are repositioned to the center screen area (1920×1080), so important information stays in front of the player.

### Cockpit View (Before & After)
[![Cockpit View (Before)](docs/images/thumb_cockpit_before.jpg)](docs/images/cockpit_before.jpg)
[![Cockpit View (After)](docs/images/thumb_cockpit_after.jpg)](docs/images/cockpit_after.jpg)

### Chase Cam (Before & After)
[![Chase Cam (Before)](docs/images/thumb_chasecam_before.jpg)](docs/images/chasecam_before.jpg)
[![Chase Cam (After)](docs/images/thumb_chasecam_after.jpg)](docs/images/chasecam_after.jpg)


## Installation Guide

1. Download BepInEx x64 for Mono Games.

    https://github.com/BepInEx/BepInEx/releases

    This plugin is built on `BepInEx 5.4.23.5 x64`, and you don't need IL2CPP support for NASCAR Heat 5.

    I would recommend using the more stable 5.x version instead of 6.x for now.

2. Extract the contents into the game's root directory where the .exe file (NASCARHeat5.exe) is usually located.

    ```text
    <STEAM_LIBRARY_DIR>\steamapps\common\NASCAR Heat 5\
    ```

3. Create the plugins folder under "BepInEx" folder, then place the plugin file (HEAT5_UWD_HUD_Fix.dll) inside.

    You can download the latest plugin from [here](https://github.com/MegatimusPrime/nascar-heat-ultrawide-hud-fix/releases/latest).

    It should look like this.
    ```text
    <STEAM_LIBRARY_DIR>\steamapps\common\NASCAR Heat 5\BepInEx\plugins\HEAT5_UWD_HUD_Fix.dll
    ```

4. Run the game once.

    This will generate config files for both the plugin and BepInEx itself.

    ```text
    <STEAM_LIBRARY_DIR>\steamapps\common\NASCAR Heat 5\BepInEx\config\HEAT5_UWD_HUD_Fix.cfg
    ```

5. (Optional) Change the target aspect ratio in the config file.

    Open the plugin's config file, then edit `TargetAspect` to the aspect ratio you want the In-Race HUD to fit into.
    ```ini
    [General]

    ## Sets the aspect ratio for the center screen area. (0 = 16:9, 1 = 16:10, 2 = 21:9)
    # Setting type: Int32
    # Default value: 0
    TargetAspect = 0
    ```

## Build Requirements

If you prefer building the plugin from the source by yourself, you would need the following requirements installed:

- BepInEx 5.4.23.5 x64
- .NET SDK 7.0.410
- NASCAR Heat 5

Rename `Directory.Build.props.default` to `Directory.Build.props`, then edit `GameManagedDir` to the game's install path on your PC.

## Legal

This mod is an independent project and is not affiliated with, endorsed by, or sponsored by the developers of NASCAR HEAT 5, Monster Games, or any other related entities. All trademarks, copyrights, and intellectual property rights belong to their respective owners.

This software is provided "as is" without any warranties, express or implied, including but not limited to warranties of merchantability, fitness for a particular purpose, or non-infringement. The authors and contributors of this mod shall not be held liable for any damages, losses, or issues arising from the use of this software.

Use this mod at your own risk. It is your responsibility to ensure compatibility with your game version and system configuration. Always back up your game files before installing any mods.

This project is licensed under the MIT License. See the LICENSE file for more details.


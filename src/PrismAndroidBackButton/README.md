# Prism Android Back Button Repro

> This reproduction utilizes the very latest prism builds only available for commercial license holders. If you are a commercial license holder, please ensure you have your nuget credentials configured on your local machine in order to restore the prism packages. If you are not a commercial license holder, in order to run this repro you will need to downgrade to a publicly available prism version (9.0.537) and remove the package mappings in the nuget.config. 

This is a reproduction app demonstrating how repeated spamming of the hardware back button can cause Prism navigation events to get chained and start throwing exceptions.

## Reproduction Steps

1. Launch the app on an Android device or emulator.
2. Pick a movie, tap to display the modal details page
3. Tap the "Add Review" button to display the modal review page
4. Press the hardware back button 3 times in quick succession (triple tap), see gif below. To do this reliably, use the [triple back-press script](#triple-back-press-script)

Expected behaviour:
The device will respond to the hardware back button events without error.

Actual behaviour:
Both modal pages dismiss and then a navigation failed event occurs, you will see the following in the debug console:
```
Prism.Navigation.PageNavigationService: Debug: Navigation occurred: NavigationPage?useModalNavigation=True/ReviewPage
Prism.Navigation.PageNavigationService: Debug: Navigation result: Success
Prism.Navigation.PageNavigationService: Debug: Navigation occurred: GoBack
Prism.Navigation.PageNavigationService: Debug: Navigation result: Success
Prism.Navigation.PageNavigationService: Debug: Navigation occurred: GoBack
Prism.Navigation.PageNavigationService: Debug: Navigation result: Success
Prism.Navigation.PageNavigationService: Debug: Navigation occurred: GoBack
Prism.Navigation.PageNavigationService: Debug: Navigation result: Failed
Prism.Navigation.PageNavigationService: Error: Navigation failed to destination: (null)
```

The `NavigationRequestContext` `Uri` property is null and the exception relates to the `MovieDetailsPage` as a `GoBackAsync` is attempted on a page that has already been dismissed.

This issue does not occur if the hardware button is pressed in a "normal" manner, i.e. not in quick succession.

## Triple back-press script

`scripts/press-back.sh` presses the Android hardware back button in immediate succession on the connected device. All presses are sent in a single `adb shell input keyevent 4 4 4` call, so there is no adb round-trip between them.

Requirements: `adb` on your `PATH` (or `ANDROID_HOME` set) and a connected device or running emulator.

From the `MauiRepros/src/PrismAndroidBackButton` directory:

```bash
cd MauiRepros/src/PrismAndroidBackButton   # from wherever you cloned the repo
chmod +x scripts/press-back.sh   # first time only
scripts/press-back.sh          # 3 presses on the connected device
scripts/press-back.sh 5        # custom number of presses
scripts/press-back.sh 3 emulator-5554   # target a specific device when several are connected
```

You can also select a device with `ANDROID_SERIAL=<serial> ./scripts/press-back.sh`.

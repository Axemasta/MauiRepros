#!/usr/bin/env bash
# Presses the Android hardware back button N times (default 3) in immediate
# succession on the connected device, using a single adb call.
#
# Usage: ./scripts/press-back.sh [count] [device-serial]
#   count          number of back presses (default 3)
#   device-serial  target device; defaults to $ANDROID_SERIAL, or the only connected device

set -euo pipefail

COUNT="${1:-3}"
SERIAL="${2:-${ANDROID_SERIAL:-}}"
KEYCODE_BACK=4

if ! [[ "$COUNT" =~ ^[1-9][0-9]*$ ]]; then
    echo "Count must be a positive integer, got '$COUNT'" >&2
    exit 1
fi

if command -v adb >/dev/null 2>&1; then
    ADB="adb"
elif [[ -x "${ANDROID_HOME:-}/platform-tools/adb" ]]; then
    ADB="$ANDROID_HOME/platform-tools/adb"
elif [[ -x "${ANDROID_SDK_ROOT:-}/platform-tools/adb" ]]; then
    ADB="$ANDROID_SDK_ROOT/platform-tools/adb"
else
    echo "adb not found. Add it to PATH or set ANDROID_HOME." >&2
    exit 1
fi

if [[ -z "$SERIAL" ]]; then
    DEVICES=()
    while IFS= read -r line; do
        DEVICES+=("$line")
    done < <("$ADB" devices | awk 'NR>1 && $2=="device" {print $1}')

    if [[ ${#DEVICES[@]} -eq 0 ]]; then
        echo "No connected Android device found." >&2
        exit 1
    elif [[ ${#DEVICES[@]} -gt 1 ]]; then
        echo "Multiple devices connected (${DEVICES[*]}). Pass a serial as the 2nd argument or set ANDROID_SERIAL." >&2
        exit 1
    fi
    SERIAL="${DEVICES[0]}"
fi

KEYS=""
for ((i = 0; i < COUNT; i++)); do
    KEYS+="$KEYCODE_BACK "
done

echo "Pressing back $COUNT time(s) on $SERIAL"
"$ADB" -s "$SERIAL" shell "input keyevent $KEYS"

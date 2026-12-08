#!/bin/bash

URL="http://localhost:5062/swagger"

(
    until curl -s -o /dev/null "$URL"; do
        sleep 1
    done

    open "$URL"
) &

OPEN_PID=$!

cleanup() {
    kill "$OPEN_PID" 2>/dev/null
    wait "$OPEN_PID" 2>/dev/null
}

trap cleanup EXIT INT TERM

dotnet run --launch-profile http
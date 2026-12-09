#!/bin/sh
# Compiles the chess rules (Assets/Scripts/Chess) together with the tests and runs them.
# Needs Mono (mcs and mono). The Unity scripts of the scene are not needed for this.
cd "$(dirname "$0")/.." || exit 1
mkdir -p Tests/bin
mcs -out:Tests/bin/ChessRulesTests.exe \
    Assets/Scripts/Chess/ChessTypes.cs \
    Assets/Scripts/Chess/ChessBoardState.cs \
    Assets/Scripts/Chess/ChessGame.cs \
    Assets/Scripts/Chess/ChessBot.cs \
    Tests/ChessRulesTests.cs || exit 1
mono Tests/bin/ChessRulesTests.exe

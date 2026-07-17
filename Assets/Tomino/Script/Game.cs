using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Tomino.Input;
using Tomino.Model;
using UnityEngine;
using UnityEngine.Windows.Speech;

namespace Tomino
{

    /// <summary>
    /// Controls the game logic by handling user input and updating the board state.
    /// </summary>
    public class Game
    {

        private int contador = 0;
        private KeywordRecognizer keywordRecognizer;
        private readonly Dictionary<string, Func<bool>> actions = new Dictionary<string, Func<bool>>();

        private string comando = "";

        public delegate void GameEventHandler();

        /// <summary>
        /// The event triggered when the game is finished.
        /// </summary>
        public event GameEventHandler FinishedEvent = delegate { };

        public event GameEventHandler PauseButton = delegate { };

        /// <summary>
        /// The event triggered when the piece is moved.
        /// </summary>
        public event GameEventHandler PieceMovedEvent = delegate { };

        /// <summary>
        /// The event triggered when the piece is rotated.
        /// </summary>
        public event GameEventHandler PieceRotatedEvent = delegate { };

        /// <summary>
        /// The event triggered when the piece finishes falling.
        /// </summary>
        public event GameEventHandler PieceFinishedFallingEvent = delegate { };

        /// <summary>
        /// The current score.
        /// </summary>
        public Score Score { get; private set; }

        /// <summary>
        /// The current level.
        /// </summary>
        public Level Level { get; private set; }

        //private GameController _gameController;

        private readonly Board _board;
        private readonly IPlayerInput _input;

        private PlayerAction? _nextAction;
        private float _elapsedTime;
        private bool _isPlaying;
        private bool _isStartRecognizer;

        /// <summary>
        /// Creates a game with specified board and input.
        /// </summary>
        /// <param name="board">The board on which the blocks will be placed.</param>
        /// <param name="input">The input used for pooling player events.</param>
        public Game(Board board, IPlayerInput input)
        {
            _board = board;
            _input = input;
            PieceFinishedFallingEvent += input.Cancel;
        }

        public bool Left()
        {
            return true;
        }

        public bool Right()
        {
            return true;
        }

        public bool Low()
        {
            return true;
        }

        public bool Top()
        {
            return true;
        }

        public bool Drop()
        {
            return true;
        }

        public bool Spin()
        {
            return true;
        }

        public bool StartGame()
        {
            return true;
        }
        public bool Parar()
        {
            return true;
        }


        /// <summary>
        /// Starts the game.
        /// </summary>
        public void Start()
        {
            if(!_isStartRecognizer)
            {
                actions.Add("esquerda", Left);
                actions.Add("direita", Right);
                actions.Add("baixo", Low);
                actions.Add("cima", Top);
                actions.Add("derrubar", Drop);
                actions.Add("cair", Drop);
                actions.Add("girar", Spin);
                actions.Add("iniciar", StartGame);
                actions.Add("parar", Parar);

                keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray(), ConfidenceLevel.Low);

                keywordRecognizer.Start();

                _isStartRecognizer = true;
            }

            


            keywordRecognizer.OnPhraseRecognized += RecognizedSpeech;

            _isPlaying = true;
            _elapsedTime = 0;
            Score = new Score();
            Level = new Level();
            _board.RemoveAllBlocks();
            AddPiece();
        }

        private void RecognizedSpeech(PhraseRecognizedEventArgs speech)
        {
            string recognizedWord = speech.text.ToLower();
            UnityEngine.Debug.Log("palavra reconhecida: " + recognizedWord);

            if (actions.ContainsKey(recognizedWord))
            {
                bool result = actions[recognizedWord].Invoke();

                if (result)
                {
                    contador++;
                    UnityEngine.Debug.Log("Contador: " + contador);
                    comando = recognizedWord;
                }
                else
                {
                    comando = "";
                }
            }
        }

        /// <summary>
        /// Resumes paused game.
        /// </summary>
        public void Resume()
        {
            _isPlaying = true;
        }

        /// <summary>
        /// Pauses started game.
        /// </summary>
        public void Pause()
        {
            _isPlaying = false;
        }

        /// <summary>
        /// Sets the player action that the game should process in the next update.
        /// </summary>
        /// <param name="action">The next player action to process.</param>
        public void SetNextAction(PlayerAction action)
        {
            _nextAction = action;
        }

        private void AddPiece()
        {
            _board.AddPiece();
            if (!_board.HasCollisions()) return;

            _isPlaying = false;
            FinishedEvent();
        }

        /// <summary>
        /// Updates the game by processing user input.
        /// </summary>
        /// <param name="deltaTime"></param>
        public void Update(float deltaTime)
        {
            if (!_isPlaying)
            {
                return;
            }

            _input.Update();

            var action = _input?.GetPlayerAction();

            if (comando == "esquerda")
            {
                action = PlayerAction.MoveLeft;
            }
            else if (comando == "direita")
            {
                action = PlayerAction.MoveRight;
            }
            else if (comando == "girar")
            {
                action = PlayerAction.Rotate;
            }
            else if (comando == "derrubar" || comando == "cair")
            {
                action = PlayerAction.Fall;
            }
            else if (comando == "descer")
            {
                action = PlayerAction.MoveDown;
            }
            else if (comando == "parar")
            {
                PauseButton();
            }

            if (action.HasValue)
            {
                HandlePlayerAction(action.Value);
            }
            else if (_nextAction.HasValue)
            {
                HandlePlayerAction(_nextAction.Value);
                _nextAction = null;
            }
            else
            {
                HandleAutomaticPieceFalling(deltaTime);
            }

            comando = "";
        }

        private void HandleAutomaticPieceFalling(float deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!(_elapsedTime >= Level.FallDelay)) return;

            if (!_board.MovePieceDown())
            {
                PieceFinishedFalling();
            }
            ResetElapsedTime();
        }

        private void HandlePlayerAction(PlayerAction action)
        {
            var pieceMoved = false;
            switch (action)
            {
                case PlayerAction.MoveLeft:
                    pieceMoved = _board.MovePieceLeft();
                    break;

                case PlayerAction.MoveRight:
                    pieceMoved = _board.MovePieceRight();
                    break;

                case PlayerAction.MoveDown:
                    ResetElapsedTime();
                    if (_board.MovePieceDown())
                    {
                        pieceMoved = true;
                        Score.PieceMovedDown();
                    }
                    else
                    {
                        PieceFinishedFalling();
                    }
                    break;

                case PlayerAction.Rotate:
                    var didRotate = _board.RotatePiece();
                    if (didRotate)
                    {
                        PieceRotatedEvent();
                    }

                    break;

                case PlayerAction.Fall:
                    Score.PieceFinishedFalling(_board.FallPiece());
                    ResetElapsedTime();
                    PieceFinishedFalling();
                    break;
            }
            if (pieceMoved)
            {
                PieceMovedEvent();
            }
        }

        private void PieceFinishedFalling()
        {
            PieceFinishedFallingEvent();
            var rowsCount = _board.RemoveFullRows();
            Score.RowsCleared(rowsCount);
            Level.RowsCleared(rowsCount);
            AddPiece();
        }

        private void ResetElapsedTime()
        {
            _elapsedTime = 0;
        }
    }
}

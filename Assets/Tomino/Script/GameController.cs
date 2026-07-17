using System;
using System.Collections.Generic;
using System.Linq;
using Tomino.Audio;
using Tomino.Input;
using Tomino.Model;
using Tomino.View;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Windows.Speech;

namespace Tomino
{
    public class GameController : MonoBehaviour
    {
        private int contador = 0;
        public GameConfig gameConfig;
        public AlertView alertView;
        public SettingsView settingsView;
        public AudioPlayer audioPlayer;
        public GameObject screenButtons;
        public AudioSource musicAudioSource;

        private Game _game;
        private UniversalInput _universalInput;

        private bool _isStartRecognizer;
        private KeywordRecognizer keywordRecognizer;
        private readonly Dictionary<string, Func<bool>> actions = new Dictionary<string, Func<bool>>();

        private string comando = "";

        public AlertButtonView alertButtonViewOnGameFinished, alertButtonViewResume, alertButtonViewNewGame, alertButtonViewExit;
        public RectTransform buttonsContainer;

        internal void Awake()
        {
            Application.targetFrameRate = 60;

            HandlePlayerSettings();
            Settings.changedEvent += HandlePlayerSettings;
        }

        internal void Start()
        {
            Board board = new(10, 20);

            gameConfig.boardView.SetBoard(board);
            gameConfig.nextPieceView.SetBoard(board);

            _universalInput = new UniversalInput(new KeyboardInput(), gameConfig.boardView.touchInput);

            _game = new Game(board, _universalInput);
            _game.FinishedEvent += OnGameFinished;
            _game.PauseButton += OnPauseButtonTap;
            _game.PieceFinishedFallingEvent += audioPlayer.PlayPieceDropClip;
            _game.PieceRotatedEvent += audioPlayer.PlayPieceRotateClip;
            _game.PieceMovedEvent += audioPlayer.PlayPieceMoveClip;
            _game.Start();

            gameConfig.scoreView.game = _game;
            gameConfig.levelView.game = _game;

            if (!_isStartRecognizer)
            {
                actions.Add("jogar novamente", Again);
                actions.Add("retomar", Return);
                actions.Add("novo jogo", NewGame);
                actions.Add("sair", Sair);

                keywordRecognizer = new KeywordRecognizer(actions.Keys.ToArray(), ConfidenceLevel.Low);

                keywordRecognizer.Start();

                _isStartRecognizer = true;
            }

            keywordRecognizer.OnPhraseRecognized += RecognizedSpeech;
            
        }

        public bool Again()
        {
            return true;
        }

        public bool Return()
        {
            return true;
        }

        public bool NewGame()
        {
            return true;
        }

        public bool Sair()
        {
            return true;
        }

        private void RecognizedSpeech(PhraseRecognizedEventArgs speech)
        {
            string recognizedWord = speech.text.ToLower();

            if (actions.ContainsKey(recognizedWord))
            {
                bool result = actions[recognizedWord].Invoke();

                if (result)
                {
                    contador++;
                    Debug.Log("Contador: " + contador);
                    comando = recognizedWord;
                    
                }
                else
                {
                    comando = "";
                }

                if(comando == "jogar novamente")
                {
                    _game.Start();

                    alertButtonViewOnGameFinished.Button.onClick.Invoke();

                    alertView.gameObject.SetActive(false);
                    comando = "";
                }
                else if(comando == "retomar")
                {
                    _game.Resume();

                    alertButtonViewResume.Button.onClick.Invoke();

                    alertView.gameObject.SetActive(false);
                    comando = "";
                }
                else if(comando == "novo jogo")
                {
                    _game.Start();

                    alertButtonViewNewGame.Button.onClick.Invoke();

                    alertView.gameObject.SetActive(false);
                    comando = "";
                }
                else if(comando == "sair")
                {
                    _game.Resume();

                    if(alertButtonViewExit != null)
                    {
                        alertButtonViewExit.Button.onClick.Invoke();
                    }
                    

                    Application.Quit();
                    comando = "";
                }
            }
        }

        public void OnPauseButtonTap()
        {
            _game.Pause();
            ShowPauseView();
        }

        public void OnMoveLeftButtonTap()
        {
            _game.SetNextAction(PlayerAction.MoveLeft);
        }

        public void OnMoveRightButtonTap()
        {
            _game.SetNextAction(PlayerAction.MoveRight);
        }

        public void OnMoveDownButtonTap()
        {
            _game.SetNextAction(PlayerAction.MoveDown);
        }

        public void OnRotateButtonTap()
        {
            _game.SetNextAction(PlayerAction.Rotate);
        }

        private void OnGameFinished()
        {
            alertView.SetTitle(TextID.GameFinished);
            alertButtonViewOnGameFinished = alertView.AddButton(TextID.PlayAgain, _game.Start, audioPlayer.PlayNewGameClip);
            alertButtonViewExit = alertView.AddButton(TextID.Settings, ShowSettingsView, audioPlayer.PlayResumeClip);
            alertView.Show();
        }

        internal void Update()
        {
            _game.Update(Time.deltaTime);
        }

        private void ShowPauseView()
        {
            alertView.SetTitle(TextID.GamePaused);
            alertButtonViewResume = alertView.AddButton(TextID.Resume, _game.Resume, audioPlayer.PlayResumeClip);
            alertButtonViewNewGame = alertView.AddButton(TextID.NewGame, _game.Start, audioPlayer.PlayNewGameClip);
            alertButtonViewExit = alertView.AddButton(TextID.Settings, ShowSettingsView, audioPlayer.PlayResumeClip);
            alertView.Show();
        }

        private void ShowSettingsView()
        {
            settingsView.Show(ShowPauseView);
        }

        private void HandlePlayerSettings()
        {
            screenButtons.SetActive(Settings.ScreenButtonsEnabled);
            gameConfig.boardView.touchInput.Enabled = !Settings.ScreenButtonsEnabled;
            musicAudioSource.gameObject.SetActive(Settings.MusicEnabled);
        }
    }
}

using UnityEngine;

namespace Tomino.Model
{
    public static class TextID
    {
        public const string NextPiece = "next";
        public const string Score = "score";
        public const string Lines = "lines";
        public const string Level = "level";
        public const string GameFinished = "game-finished";
        public const string GamePaused = "game-paused";
        public const string PlayAgain = "play-again";
        public const string Resume = "resume";
        public const string NewGame = "new-game";
        public const string Settings = "settings";
        public const string Music = "music";
        public const string ScreenButtons = "screen-buttons";
        public const string Theme = "theme";
        public const string DefaultTheme = "theme-default";
        public const string AutumnTheme = "theme-autumn";
        public const string SummerTheme = "theme-summer";
        public const string TealTheme = "theme-teal";
        public const string Close = "close";
    }

    [CreateAssetMenu(fileName = "Localization", menuName = "Tomino/Localization", order = 3)]
    public class Localization : ScriptableObject
    {
        public string GetLocalizedTextForID(string textID)
        {
            if (textID == TextID.GamePaused)
            {
                return "JOGO PAUSADO";
            }
            else if (textID == TextID.NextPiece)
            {
                return "próximo";
            }
            else if (textID == TextID.Score)
            {
                return "pontos";
            }
            else if (textID == TextID.Lines)
            {
                return "linhas";
            }
            else if (textID == TextID.Level)
            {
                return "nível";
            }
            else if (textID == TextID.GameFinished)
            {
                return "JOGO FINALIZADO";
            }
            else if (textID == TextID.PlayAgain)
            {
                return "JOGAR NOVAMENTE";
            }
            else if (textID == TextID.Resume)
            {
                return "RETOMAR";
            }
            else if (textID == TextID.NewGame)
            {
                return "NOVO JOGO";
            }
            else if (textID == TextID.Settings)
            {
                return "SAIR";
            }
            else if (textID == TextID.Music)
            {
                return "MÚSICA";
            }
            else if (textID == TextID.ScreenButtons)
            {
                return "BOTÕES DA TELA";
            }
            else if (textID == TextID.Theme)
            {
                return "TEMA";
            }
            else if (textID == TextID.DefaultTheme)
            {
                return "TEMA PADRÃO";
            }
            else if (textID == TextID.AutumnTheme)
            {
                return "OUTONO";
            }
            else if (textID == TextID.SummerTheme)
            {
                return "VERÃO";
            }
            else if (textID == TextID.TealTheme)
            {
                return "CERCETA";
            }
            else if (textID == TextID.Close)
            {
                return "FECHAR";
            }
            else
            {
                return "<null>";
            }
        }
    }
}

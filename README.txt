TETRIS POR COMANDO DE VOZ
==========================

Jogo de Tetris desenvolvido em Unity, jogavel por teclado/toque ou por
comandos de voz em portugues (ex: "esquerda", "direita", "girar",
"derrubar", "cair").


COMO FUNCIONA
-------------

- GameController monta o tabuleiro (Board) e instancia a logica pura
  do jogo (Game), que nao depende do Unity/MonoBehaviour
- Entrada combinada de teclado e toque via UniversalInput
- Reconhecimento de voz via
  UnityEngine.Windows.Speech.KeywordRecognizer, que dispara
  OnPhraseRecognized quando reconhece uma das frases-chave cadastradas
- O texto reconhecido e convertido em uma PlayerAction (mover, girar,
  derrubar) e processado no loop de atualizacao do jogo


COMANDOS DE VOZ DISPONIVEIS
-----------------------------

Durante a partida: esquerda, direita, girar, derrubar / cair, descer,
cima, baixo, iniciar, parar

Nos menus: jogar novamente, retomar, novo jogo, sair


STACK
-----

- Unity 2022.3.7f1 (ver ProjectSettings/ProjectVersion.txt)
- C#
- UnityEngine.Windows.Speech para reconhecimento de voz


ESTRUTURA
---------

Assets/Tomino/
|-- Script/
|   |-- Model/     Logica do jogo (Game, Board, Piece) - independente do Unity
|   |-- View/      Componentes visuais (MonoBehaviours)
|   |-- Input/     Entrada de teclado/toque (UniversalInput)
|   |-- Audio/     Efeitos sonoros
|   `-- Shared/    Utilitarios compartilhados
|-- Scene/         Cenas do jogo
|-- Prefab/        Prefabs (pecas, UI)
|-- Sprite/        Assets visuais
|-- Sound/ Music/  Audio
|-- Localization/  Textos localizados
`-- Test/Editor/   Testes de editor


COMO ABRIR E RODAR
-------------------

1. Instale o Unity Hub (https://unity.com/download) e, atraves dele,
   o Editor na versao 2022.3.7f1 (ou compativel)
2. Abra este diretorio como projeto no Unity Hub
3. Abra a cena principal em Assets/Tomino/Scene/
4. Rode no Editor (Play) ou gere um build para Windows Standalone/UWP
   - o reconhecimento de voz (UnityEngine.Windows.Speech) so funciona
   nessas plataformas


OBSERVACOES
-----------

- Reconhecimento de voz e restrito ao Windows: a API
  UnityEngine.Windows.Speech nao esta disponivel em builds para
  macOS, Linux ou mobile. Rodar em outra plataforma exigiria trocar
  para outro SDK de reconhecimento de voz.

- Corrigido nesta revisao: GameController reinscrevia o handler de
  reconhecimento de voz (OnPhraseRecognized) a cada fim de partida,
  sem nunca remover a inscricao anterior - isso fazia cada frase
  reconhecida disparar multiplas vezes apos algumas partidas. A
  inscricao agora ocorre uma unica vez, na inicializacao.

- Corrigido nesta revisao: o comando de voz "cair" era testado no
  codigo mas nunca estava registrado como palavra-chave reconhecida
  (so "derrubar" funcionava). Agora "cair" tambem e reconhecido como
  sinonimo de "derrubar".

- Este projeto nao foi compilado/testado nesta revisao porque o Unity
  Editor nao esta instalado no ambiente usado - foi feita apenas
  revisao estatica do codigo-fonte (sem erros de sintaxe ou
  referencias invalidas encontradas). Recomenda-se abrir o projeto no
  Unity Editor e testar antes de considerar 100% validado.

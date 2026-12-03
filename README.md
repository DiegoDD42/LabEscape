# Fuga do Laboratório

Jogo 3D de ação e quebra-cabeça em terceira pessoa, desenvolvido em **Unity + C#** para a disciplina **Projeto de Jogos Digitais II**.

Um robô preso em um laboratório precisa coletar células de energia para abrir as portas e escapar. No caminho, lasers causam dano, e caixas empurráveis servem de escudo contra os feixes ou de degrau para alcançar lugares altos.


## Como jogar

| Ação | Controle |
| --- | --- |
| Mover | W A S D ou setas |
| Pular | Espaço |
| Girar a câmera | Mouse |
| Empurrar caixa | Andar contra a caixa |
| Botões dos menus | Clique do mouse |

**Objetivo:** coletar as células de cada sala para abrir a porta seguinte e chegar à saída antes de perder toda a vida.

- **Sala 1:** lasers fixos sob um teto baixo. Empurre a caixa até a frente do laser para bloquear o feixe.
- **Sala 2:** um laser se move de um lado para o outro, e uma célula está em uma plataforma alta. Espere o feixe passar e use a caixa como degrau.

O robô tem 3 pontos de vida. A partida termina em vitória ao entrar na saída, ou em derrota quando a vida chega a 0. Nas duas telas finais é possível tentar de novo ou voltar ao menu.

## Como executar

### Pelo Editor do Unity
1. Instale o **Unity 6000.3.23f1** pelo Unity Hub.
2. Clone o repositório:
   ```bash
   git clone https://github.com/DiegoDD42/LabEscape
   ```
3. No Unity Hub, clique em **Add → Add project from disk** e selecione a pasta do projeto.
4. Abra a cena `Assets/Scenes/Menu.unity` e aperte **Play**.

> No Editor, **Esc** libera o mouse; um clique na janela Game volta a travá-lo.



## Funcionalidades

- Controle do personagem com CharacterController, pulo e gravidade
- Câmera em terceira pessoa controlada pelo mouse, que não atravessa paredes
- Caixas com **Rigidbody** que podem ser empurradas e bloqueiam os lasers
- Lasers com **Raycast** e LineRenderer; um deles animado, varrendo o caminho
- Contagem de células por sala, com portas animadas que abrem ao completar cada sala
- Vida com invulnerabilidade temporária após o dano e animação de morte
- HUD com contador de células e barra de vida
- Menu, tela de vitória e tela de derrota com reinício
- Música contínua entre as cenas e efeitos sonoros de coleta, dano, porta e clique

## Estrutura do projeto

```
Assets/
  Scenes/        Menu e Fase
  Scripts/       scripts C#
  Prefabs/       Player, Caixa, Célula, Laser, Porta, Musica
  Animations/    Animator Controllers e clips
  Models/        modelos 3D (Kenney)
  Audio/         música e efeitos sonoros
```

### Scripts

| Script | Responsabilidade |
| --- | --- |
| `PlayerController.cs` | Movimento, pulo, gravidade, animações, morte e empurrar caixas |
| `CameraFollow.cs` | Câmera orbital com mouse e colisão com paredes |
| `GameManager.cs` | Salas, contagem de células, vitória, derrota e reinício |
| `PlayerHealth.cs` | Vida, dano e invulnerabilidade |
| `EnergyCell.cs` | Coleta das células de energia |
| `RoomEntry.cs` | Detecta a entrada na sala seguinte |
| `ExitZone.cs` | Detecta a chegada à saída |
| `ExitDoor.cs` | Abertura das portas com animação |
| `Laser.cs` | Feixe com Raycast, dano e bloqueio por objetos |
| `UIManager.cs` | HUD e telas de vitória/derrota |
| `MenuManager.cs` | Botões do menu principal |
| `MusicPlayer.cs` | Música persistente entre cenas e som de clique |
| `ButtonClickSound.cs` | Toca o clique ao pressionar um botão |

## Documentação

O Game Design Document (GDD) está em [`Documentacao/`](Documentacao/).

## Equipe

| Integrante | Área |
| --- | --- |
| Heitor Marques Magalhães | Jogador, câmera e animações do robô |
| José Márcio Pinho Silva | Lógica do jogo |
| Diego Dantas Domingues | Física, lasers, caixas e portas |
| João Pedro Ribeiro Lourenço | Interface, menus e áudio |
| Marcos Vinícius Cardoso Araújo | Fase, arte, iluminação e GDD |

## Créditos

- **Modelos 3D (robô, cenário e portas):** [Kenney](https://kenney.nl) — CC0
- **Música:** Evolving Space Drone, por Speedenza — https://freesound.org/people/Speedenza/sounds/204925/ (CC BY-NC 3.0)
- **Efeitos sonoros:** UiAudio por Kenney —  https://kenney.nl/assets/ui-audio (CC0)
- **Projeto-base:** Plataforma3D, material da disciplina

Scripts escritos pela equipe com apoio de IA para geração e revisão; cada integrante revisou e testou os scripts da sua área.

---

Projeto acadêmico desenvolvido para a disciplina Projeto de Jogos Digitais II, 2026.

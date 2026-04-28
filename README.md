#### 2026 Open World Game Template 1.0 (Unity 6)
by Animus Lab

# Project Settings
- Render Pipeline: Universal Render Pipeline (URP)
- Platforms: PC (Keyboard/Mouse, Gamepad)

# Player | EN
- Uses a State Machine; each state is a separate class (Idle, Jump, etc.)
- 'PlayerInstaller' handles dependency injection
- 'PlayerEvents' handles notifications (Observer Pattern)
  - Used by: audio, UI, VFX

# Player | PT-BR
- Usa State Machine; cada estado é uma classe separada (Idle, Jump, etc.)
- 'PlayerInstaller' cuida da injeção de dependências
- 'PlayerEvents' cuida das notificações (Observer Pattern)
  - Usado por: áudio, UI, VFX
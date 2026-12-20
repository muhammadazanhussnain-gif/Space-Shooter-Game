SPACE SHOOTER - BASIC VERSION
============================

HOW TO RUN
1. Right-click the downloaded ZIP > Properties > Unblock > Apply
   (if the Unblock option is shown).
2. Extract the ZIP to a new folder.
3. Open spaceshooter.slnx in Visual Studio and press F5.

CONTROLS
Left / Right - Move
Space        - Fire
R            - Restart after Game Over

GAME RULES
- One enemy moves down. Shooting it earns 10 points and it respawns.
- Starting lives: 3. Lose one life if an enemy hits the player or escapes.
- At zero lives the game stops and displays the final score.

CODE
Form1.cs follows the original Timer and PictureBox style.
The enemy is a single PictureBox (myEnemy) on the Form Designer.
Bullets are stored in the original FireList.
Three original WAV sound effects are played with System.Media.SoundPlayer.
All original pictures are retained; the enemy is the same bullet picture
turned upside down. The smaller bullet and enemy are pre-sized PNG files.
No new libraries were added.

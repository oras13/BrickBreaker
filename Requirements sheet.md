1. **Introduction**
- You must build your app using .NET 10.0.
- You must use a GitHub repository and make regular, meaningful commits throughout development.
One or two commits is not sufficient: commits should reflect the progression of your work.
- **ENSURE ALL REQUIRED FILES ARE INCLUDED IN YOUR SUBMISSION**.
	- This includes the solution (.sln) file in the correct place.
	- All pages (XAML and code-behind files) and all other class files.
	- The project (.csproj) file(s).
	- The Resources, Platforms and Properties folders, along with any other required files.
- If required files are missing and your app does not compile, you may receive zero marks. If your code does not compile or crashes before it loads, you may receive zero marks.
This document describes the minimum requirements. Simply implementing everything listed will not automatically earn full marks. You are expected to make design decisions and develop the application  beyond the bare minimum.
The more you extend and improve the project, the higher the marks you can achieve, provided the
additional features work properly.
If Visual Studio reports that a method or control is obsolete, do not use it. Find the current alternative.
2. **General Requirements**
The project must be a standard .NET MAUI App. Do not use .NET MAUI Blazor.
Use the standard .NET MAUI libraries and the libraries covered in lectures/labs or explicitly mentioned in this brief. Do not use the .NET MAUI Community Toolkit or other additional packages unless they are explicitly approved.
Your application must compile and run on both Windows and Android. You must test it on both
platforms.
Your app should have multiple pages and appropriate navigation. Use data binding where it is useful, and put additional classes in separate .cs files rather than putting the entire application into the page code-behind.
Your app must provide a usable interface at typical phone and desktop window sizes. Do not design only for the dimensions of the emulator or computer on which you develop it.
You must implement appropriate error handling. The app should not crash because a file is missing, an API request fails, an image cannot be loaded, or the user enters unexpected data.
**2.1** *GitHub and Submission*
Create a GitHub repository for your project and make regular, meaningful commits as you develop it.
Include a text file containing the link to your GitHub repository. If the repository is private, invite
DonH-ITS.
Delete the bin and obj folders before creating your submission ZIP file.
Include the complete solution folder: solution and project files, all source files, XAML files, resources,
platform files and any other required content.
ZIP the solution folder and submit it through Moodle. Use the following filename format (replace the
names and app name):
LastName FirstName AppName.zip.
3. **Deadline and Code Defence**
The deadline is the end of the semester. The exact date will be confirmed on Moodle. You should aim to submit well before the deadline rather than leaving the project until the final week.
Code demonstrations and explanations will take place during the exam period. Students will be selected at random and contacted with the time and location. If you are selected, you must attend; this is a compulsory part of the assessment. You should keep your project available and ensure that it can be run on the platforms specified in this brief.
The purpose is to assess your understanding of the work you have submitted, not simply whether you recognise your application. You may be asked to explain a field, property or method, describe a concept used in your code, or make a small change to the application (for example, adjusting a timer). You should understand the code and be able to explain the decisions behind your implementation.
4. **Requirements for All Projects**
**5.1** *User Interface*
Your application must have a suitable, well-designed interface. Plan the main pages before you start implementing them. The interface should be consistent, easy to navigate and appropriate for both Windows and Android. Use layout controls appropriately and make sensible use of images, icons, colours and other visual elements.
Include suitable interaction and animation where it improves the experience. The application should not feel like a collection of static pages.
**5.2** *Settings*
Every project must include a settings page. Implement at least three meaningful settings that are
relevant to your application. Examples include:
- Light/dark appearance or a choice of colour theme.
- Text size or other display preferences.
- Units, sorting preferences or default filters (where relevant).
- Sound and animation preferences (particularly relevant to the game).
- Difficulty or other gameplay preferences (where relevant).
Settings must be saved locally and restored when the app is restarted. A setting that is displayed but does not actually affect the application does not count.
**5.3** *File Saving and Loading*
Every project must save and load meaningful application data using local files. Use JSON for structured data. You should use the MAUI application data directory rather than writing files to an arbitrary location.
Your application must:
- Save the user’s data when appropriate.
- Load the saved data when the application starts.
- Handle the situation where a file does not yet exist (first run).
- Handle invalid or damaged saved data without crashing.
- Keep settings and the main application data in an appropriate structure. You do not need to use a database.
The particular information you save will depend on the project. Each option below specifies a minimum.
You should identify any additional information that would be useful to save.
**5.4** *Custom Image*
Each project must allow the user to select a custom image from their device using the .NET MAUI
FilePicker. The selected image must be used within the application and remain available when the application is closed and reopened. The image could be an avatar, an image associated with a location or book, or a custom paddle image in Breakout.
6. **Breakout**
Build a Breakout-style arcade game. The player controls a paddle at the bottom of the screen and uses it to bounce a ball towards a wall of bricks. The aim is to destroy all the bricks without allowing the ball to fall below the paddle.
This project does not require an API. The challenge is to create a responsive, enjoyable game with working movement, collision detection, game states and animation.
**6.1** *The Game*
Your game should include:
- A paddle controlled by the user. On a phone, the player should be able to control it using touch; on Windows, mouse input should also be supported.
- A ball that moves continuously while the game is running.
- Walls that cause the ball to bounce back into the playing area.
- A grid or arrangement of bricks that the ball can hit and destroy.
- Collision detection between the ball and the paddle, walls and bricks.
- A score that increases when bricks are destroyed.
- A limited number of lives. The player loses a life when the ball passes the paddle.
- A game-over state and a way to start a new game.
- A win state when all required bricks have been destroyed.
**6.2** *Game States and Levels*
The application should include a start/menu screen, a playing state, a paused state and a game-over or level-complete state. The player must be able to pause and resume the game.
Include at least three levels. Levels should vary in their brick layout or difficulty. The game should become more challenging as the player progresses. For example, the ball may become faster or later levels may include stronger bricks.
**6.3** *Hints for Ball Movement and Collision Detection*
You do not need to implement realistic physics. A simple arcade model is sufficient. Represent the ball’s
movement using its position and two velocity values:
- velocityX: how far the ball moves horizontally on each update.
- velocityY: how far the ball moves vertically on each update.
On each timer update, add the velocity values to the ball’s position. When the ball hits a vertical wall, reverse the horizontal velocity. When it hits the top wall, reverse the vertical velocity. You will need to detect when the ball overlaps or intersects the paddle and bricks.
The angle after a paddle collision can be adjusted according to where the ball hits the paddle. A hit near the centre can send the ball mostly upwards; a hit nearer either end can send it diagonally. You can calculate how far from the paddle centre the ball hits and use that value to adjust the horizontal velocity. You do not need a complicated trigonometric or physics simulation.
You are encouraged to start with a simple working version: get the ball moving, make it bounce off the walls, and then add the paddle and bricks. Test each part before adding the next.
**6.4** *Additional Gameplay Features*
Your game must include at least two additional gameplay features beyond the basic game described above.
Examples include:
- Different brick types that require more than one hit to destroy.
- Power-ups, such as a wider paddle, an extra life or a temporary slow-motion effect.
- A multi-ball power-up.
- Bonus points for completing a level quickly or without losing a life.
- Special levels with different brick arrangements.
- A limited-use ability that the player can activate.
**6.5** *Animation and Presentation*
Use animation to make the game feel responsive. Examples include:
- Smooth ball and paddle movement.
- A visual effect when a brick is hit or destroyed.
- Animations when a life is lost or a level is completed.
- Visual feedback when a power-up is collected.
- A suitable background and consistent visual style.
**6.6** *Saving and Loading*
Save and restore at least:
- The highest score.
- Levels unlocked or completed, and the player’s best score for each level.
- User settings.
You may also save additional information such as selected paddle/ball appearance or game statistics.
**6.7** *Settings*
Include at least three useful settings. Examples include:
- Sound effects on/off or volume.
- Animation speed or reduced-motion option.
- Paddle or ball appearance.
- Difficulty setting.
- Light/dark theme or a choice of game colours.
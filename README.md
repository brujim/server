![alt text](https://cdn.discordapp.com/attachments/933483487909011500/933508253105664052/tvp2.png)

**The Violet Project**
 ==============
Welcome to TVP.
The best recreation of RealOTS (Tibia game-server 7.72) simulator that has been ever accomplished.
In honor of my deceased grandmother, Violeta Morillo.

## **1. Compiling TVP**

**Compiling under Ubuntu**
 1. Clone the repository using either git or Github Desktop
 2. Execute these commands in your terminal
> $ sudo apt install git cmake build-essential libluajit-5.1-dev libmysqlclient-dev libboost-system-dev libboost-iostreams-dev libboost-filesystem-dev libpugixml-dev libcrypto++-dev libfmt-dev
> $ mkdir build && cd build $ cmake ..
> $ mv tvp ..
> $ ./tvp
 3. TVP should now boot successfully after you configure your config.lua with your database configuration.

**2. Compiling under Windows**

 1. Install vcpkg (clone the repository, follow vcpkg guide in how to install it)
 2. Execute the following command in Powershell or Windows Terminal (while being in vcpkg folder)
> .\vcpkg install --triplet x64-windows boost-iostreams boost-asio boost-filesystem boost-system boost-variant boost-lockfree luajit libmariadb pugixml cryptopp fmt

 3. Open the solution file with Visual Studio Community 2022 and select build as release.
 4. Configure your database settings as needed and execute TVP game binary.

## 2. TVP Sector System
TVP has dropped official OTBM support in exchange with sector system.
The OTBM and spawns.xml and houses.xml are saved as project files to be used only for mapping, not for the live-game environment or testing in general.

This approach was taken given the dangers we may encounter with broken OTBM files while saving from RME, power outtakes, or hard drive issues in general.

Sector system comes with a reworked spawns and houses systems for their data in general, meaning that all of the data including the map itself is visible and readable to the human-eye and one can make changes as needed and even have understandable backups and also keep track of what is being changed in the game map when hiring mappers.

**Sector Folders**
TVP has two folders that contain the sector files that are being used by the game-server.

 1. /data/map-sectors/ = for the original map sectors that have been exported from RME.
 2. /gamedata/sectors/ = from a live game environment that has been exported from the game map during server save.
 
*Sectors from the gamedata are only loaded when there are no sector files within that folder, otherwise the original map sectors will be loaded.*

**Exporting Sector files from RME**

 1. First proceed opening your map (as OTBM) with the new RME that is used in TVP.
 2. Head to File -> Export -> Export sectors.
 3. Select /data/map-sectors/ folder or whatever folder you prefer.
 4. Copy towns.dat, houses.dat and spawns.dat and place them in the /data/ folder of TVP.

**Loading Individual Sector Folders for Events**
If you plan on loading a sector file within TVP for an event, or whatever, you may do so as follow:
*Individual sector folders do not support loading spawns or towns or houses data.*

 1. Export your OTBM map as sector files into any folder you prefer.
 2. In game, through lua, call:
> Game.loadSectors(folderPath)
> 
In order to unload the previously loaded sectors and restore the original ones from those coordinates execute the following command:

> Game.unloadSectors(folderPath)

Unloading sectors simply restore whatever tiles were within those coordinates when sectors are loaded after the game has already started.


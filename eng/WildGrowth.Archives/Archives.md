# Archives Structure

## Configurations

Folder containing all the documents stored in the CosmosDB in the ``Configurations`` container.

### Classes

Contains all the classes details configuration.

- How to add a new class :
    - [Folder](./Configurations/Classes)
    - [File naming convention](#classes-2)
    - [File template](./Configurations/ClassTemplate.jsonc)
    - Add the document to the CosmosDB

### Raids

Contains all the raids details configuration.

- How to add a new raid :
    - [Folder](./Configurations/Raids)
    - [File naming convention](#raids-1)
    - [File template](./Configurations/RaidTemplate.jsonc)
    - Add the document to the CosmosDB

## Assets

Folder containing all the graphics assets present in the application stored in a Storage Account, inside a Blob Storage.

***TODO:** Add the blob storage names*

### Classes

#### Images

Contains all the images of the classes.

- How to add a new class image :
    - Go to the [official site](https://www.playlostark.com/en-us/game/classes)
    - Select the desired class
    - Open the developer console
    - Go to the ``Network`` section
    - Download the image named ``LA_ADVANCED_CLASS_DETAILS_{{ClassName}}`` **⚠️ Not the Mobile one ⚠️**
    - [Folder](./Assets/Classes/Images)
    - File naming : [Archive naming convention](#classes-2)
    - Add the image to the Storage Account
    - Add the blob url to the ``Archives/Configurations/Classes/XXX-{{ClassName}}Class.json``.``ImageUrl``

#### Icons

Contains all the svg icons of the classes.

- How to add a new class icon :
    - Go to the [official site](https://www.playlostark.com/en-us/game/classes)
    - Select the desired class
    - Open the developer console
    - Go to the ``Elements`` section
    - Found and copy/download the html of the svg
    - Collapse the empty tags (ex : ``<path ...></path> to <path .../>``)
    - Remove the ``<g>`` tags
    - Make the <path> tags single line
    - Remove the attibutes on ``<svg>`` :
        - x="..."
        - y="..."
        - class="..."
    - [Folder](./Assets/Classes/Icons)
    - File naming : [Archive naming convention](#classes-2)
    - Add the icon to the Storage Account
    - Add the blob url to the ``Archives/Configurations/Classes/XXX-{{ClassName}}Class.json``.``IconUrl``

# Archive Naming

## Classes

``XXX-{{ClassName}}Class.extension``

- **XXX** : Represent the group number and the number of the class in the group
    - ⚠️ ^X == ``Archives/Configurations/Classes/XXX-{{ClassName}}Class.json``.``Group``
    - XX$ == Number to increment
    - Group Numbers (Refer
      to [ClassGroupType](../../WildGrowth.Domain/Entities/Configurations/Types/ClassGroupType.cs)) :
        - **Warrior** : 1
        - **Mage** : 2
        - **MartialArtist** : 3
        - **Gunner** : 4
        - **Assassin** : 5
        - **Specialist** : 6

## Raids

``XXX-{{RaidName}}Raid.extension``

- **XXX** : Represent the order of the raid on the tracker
    - ⚠️ XXX == ``Archives/Configurations/Raids/XXX-{{RaidName}}Raid.json``.``Order``
- **RaidName** : The name of the raid
    - ⚠️ RaidName == ``Archives/Configurations/Raids/XXX-{{RaidName}}Raid.json``.``Label``
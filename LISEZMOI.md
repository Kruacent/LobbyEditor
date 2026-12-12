# Éditeur du lobby Kruacent

Projet Unity 6000.3.9f1 qui sert à dessiner le lobby, puis à l'exporter en C# pour le plugin.

## Ouvrir

1. Unity Hub → **Add** → **Add project from disk** → choisir ce dossier `LobbyEditor`.
2. À la première ouverture, la scène `Assets/Lobby/Lobby.unity` se crée toute seule avec le lobby actuel.

## Modifier

- Tout ce qui est sous l'objet **Lobby** part en jeu. Chaque enfant direct (Structure, Fireplace, Bar…) devient une partie du code : tu peux en créer d'autres et ranger tes objets dedans.
- Menu **Kruacent → Ajouter** : cube, cylindre, sphère, lumière, texte, cible Class-D, objet à ramasser.
- Un cube ou une sphère ajoutés avec le menu Unity classique (GameObject → 3D Object) passent aussi en jeu.
- **Couleur et collision** : composant `LobbyPrimitive`.
  - Une couleur HDR d'intensité au-dessus de 1 fait briller l'objet.
  - Un alpha sous 1 le rend transparent.
- **Lumières** : composant Light de Unity, de type Point ou Spot. Le rendu en jeu n'est pas identique à Unity : vérifie toujours en jeu.
- **Cibles** : composant `LobbyTarget`. Leur face dessinée regarde vers la ligne rouge.
- **Établi d'armes** : composant `LobbyWorkstation` (menu Kruacent → Ajouter → Établi d'armes). C'est l'établi du jeu pour changer les accessoires des armes. Sa face avant regarde vers la ligne bleue.
- **Spawn** : l'objet `Spawn`. Les joueurs apparaissent dessus et regardent vers son axe Z (bleu).
- **Objets à ramasser** : `LobbyItemSpot`.
  - Objet du jeu : nom d'ItemType, par exemple `GunE11SR`.
  - Objet custom : coche **custom** et mets le nom de sa classe, par exemple `RedbullEnergy`.
- **Zone du lobby** : cadre bleu clair, réglable sur l'objet Lobby. Garde tout le décor dedans : un joueur qui s'en éloigne trop est ramené au spawn.
- Un objet désactivé n'est pas exporté.

## Exporter

**Kruacent → Exporter le lobby en C#** (Ctrl+Maj+E). Ça réécrit `KruacentExiled/Misc/Features/LobbyRoom/LobbyRoomModel.cs`. Il reste ensuite à recompiler le plugin.

Ne modifie pas `LobbyRoomModel.cs` à la main : le prochain export l'écrase.

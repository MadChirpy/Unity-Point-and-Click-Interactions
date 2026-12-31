# Unity Point-and-Click Interactions
A basic version of the point-and-click interaction system used in [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
It's fairly simple, but you can use it in creative ways and it can easily be expanded upon.

## How to use
Add the Interactable component to a GameObject with an Image, then add components for all the interactions you want to trigger when this object is clicked, that's basically it!

## Adding new interactions
Adding new interactions is very simple. 
- Make a new class with the IInteractable interface.
- Add the Interact method with your new interaction.
```csharp
public class DoSomethingOnClick : MonoBehaviour, IInteractable
{
    void IInteractable.Interact()
    {
        // Do something
    }
}
```

## About Me

I go by MadChirpy and I'm a indie game developer and content creator. I stream on [Twitch](https://www.twitch.tv/madchirpy), post videos on [YouTube](https://www.youtube.com/@MadChirpy), and I'm currently working on a point-and-click adventure called [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
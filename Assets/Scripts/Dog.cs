using UnityEngine;
using UnityEngine.InputSystem;

// INHERITANCE : This class inherits from the Animal class
public class Dog : Animal
{
    private AudioSource Audio;

    private void Awake()
    {
        JumpHeight = 5.0f;
        MoveSpeed = 15.0f;

        Audio = gameObject.GetComponent<AudioSource>();
    } 

    protected new void Update()
    {
        base.Update();
        EmitSound();
    }

    protected override void EmitSound()
    {
        if (Keyboard.current.eKey.isPressed)
        {
            Audio.Play();
        }
    }
}

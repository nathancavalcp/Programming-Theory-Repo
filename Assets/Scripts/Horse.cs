using UnityEngine;
using UnityEngine.InputSystem;

public class Horse : Animal
{
    private AudioSource Audio;
    private void Awake()
    {
        JumpHeight = 10.0f;
        MoveSpeed = 20.0f;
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

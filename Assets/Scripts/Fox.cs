using UnityEngine;
using UnityEngine.InputSystem;

public class Fox : Animal
{
    private AudioSource Audio;
    private void Awake()
    {
        JumpHeight = 7.0f;
        MoveSpeed = 12.0f;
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

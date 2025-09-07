using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export]
	public float Speed { get; set; } = 50f;
	
	[Export]
	public AnimatedSprite2D Animator { get; set; }
	
	public override void _Ready()
	{
	}
	
	 public override void _PhysicsProcess(double delta)
	{
		Velocity = Input.GetVector("left", "right", "up", "down") * Speed;
		if (Velocity == Vector2.Zero)
			{
				Animator.Play("idle");
			}
			else
			{
				Animator.Play("run");
			}
			
		MoveAndSlide();
	}
}

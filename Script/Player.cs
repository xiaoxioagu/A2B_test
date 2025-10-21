using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export]
	public float Speed { get; set; } = 50f;
	
	[Export]
	public AnimatedSprite2D Animator { get; set; }
	
	private bool _facingRight = true;
	
	public override void _Ready()
	{
	}
	
	 public override void _PhysicsProcess(double delta)
	{
		Vector2 inputVector = Input.GetVector("left", "right", "up", "down");
		Velocity = inputVector * Speed;
		
		if (inputVector.X != 0)
		{
			_facingRight = inputVector.X > 0;
			Animator.FlipH = !_facingRight; // 如果面朝左，水平翻转精灵
		}
		
		bool isMoving = inputVector != Vector2.Zero;
		
		if (!isMoving)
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

using Godot;
using Godot.Collections;
using System.Collections.Generic;

[Tool]
public partial class SceneData : Node3D
{
	public Array<AnimatedNode> animatedNodes = new Array<AnimatedNode>();

    public int AddToArray(AnimatedNode toAdd)
    {
        animatedNodes.Add(toAdd);
        return animatedNodes.Count-1;
    }

    public void RemoveFromArray(AnimatedNode toRemove)
    {
        animatedNodes.Remove(toRemove);
    }

    public override void _Ready()
    {
        
        PaintingController.instance.SetAnimatedTransArray(animatedNodes);
    }

}

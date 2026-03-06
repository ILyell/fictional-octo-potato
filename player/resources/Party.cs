using Godot;
using Godot.Collections;

using System;
[GlobalClass]
public partial class Party : Resource
{
   [Export] public Godot.Collections.Array<PartyMember> PartyMembers = new();
}

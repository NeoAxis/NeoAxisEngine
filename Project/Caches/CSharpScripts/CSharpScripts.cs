#if DEPLOY
namespace Scripts {
// Auto-generated file. This source file is used to compile for Android, UWP, it is included into a Project csproj.
using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Dream;
using Dream.Editor;
using Project;

[CSharpScriptGeneratedAttribute("aW50IE1ldGhvZCggaW50IGEsIGludCBiICkKewoJcmV0dXJuIGEgKyBiOwp9Cg==")]
public class DynamicClassEFE66A74484991C50F6D2BF75AD19B08A7F2F3AB36497CEFF9B0405E15C4EB2C
{
    public Dream.CSharpScript Owner;
    int Method(int a, int b)
    {
        return a + b;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uX0NsaWNrKERyZWFtLkJ1dHRvbjNEIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvcikKewoJdmFyIHNjZW5lID0gc2VuZGVyLlBhcmVudFNjZW5lOwoKCS8vIEdldCBvYmplY3QgdHlwZS4KCXZhciByZXNvdXJjZU5hbWUgPSBAIlNhbXBsZXNcU3RhcnRlciBDb250ZW50XE1vZGVsc1xTY2ktZmkgQm94XFNjaS1maSBCb3gub2JqZWN0aW5zcGFjZSI7Cgl2YXIgYm94VHlwZSA9IE1ldGFkYXRhTWFuYWdlci5HZXRUeXBlKHJlc291cmNlTmFtZSk7CglpZihib3hUeXBlID09IG51bGwpCgl7CgkJTG9nLldhcm5pbmcoIk9iamVjdCB0eXBlIGlzIG51bGwuIik7CgkJcmV0dXJuOwoJfQoJCgkvLyBDcmVhdGUgdGhlIG9iamVjdCB3aXRob3V0IGVuYWJsaW5nLgoJdmFyIGJveCA9IChNZXNoSW5TcGFjZSlzY2VuZS5DcmVhdGVDb21wb25lbnQoYm94VHlwZSwgZW5hYmxlZDogZmFsc2UpOwoJLy92YXIgb2JqID0gc2NlbmUuQ3JlYXRlQ29tcG9uZW50PE1lc2hJblNwYWNlPihlbmFibGVkOiBmYWxzZSk7CgoJLy8gU2V0IGluaXRpYWwgcG9zaXRpb24uCgl2YXIgcmFuZG9tID0gbmV3IEZhc3RSYW5kb20oKTsKCWJveC5UcmFuc2Zvcm0gPSBuZXcgVHJhbnNmb3JtKAoJCW5ldyBWZWN0b3IzKDIgKyByYW5kb20uTmV4dCgwLjAsIDQuMCksIDggKyByYW5kb20uTmV4dCgwLjAsIDQuMCksIDEwICsgcmFuZG9tLk5leHQoMC4wLCA0LjApKSwgCgkJbmV3IEFuZ2xlcyhyYW5kb20uTmV4dCgzNjAuMCksIHJhbmRvbS5OZXh0KDM2MC4wKSwgcmFuZG9tLk5leHQoMzYwLjApKSk7CgkKCS8vIEVuYWJsZSB0aGUgb2JqZWN0IGluIHRoZSBzY2VuZS4KCWJveC5FbmFibGVkID0gdHJ1ZTsKCgkvL3ZhciBsaWdodCA9IHNjZW5lLkdldENvbXBvbmVudCgiRGlyZWN0aW9uYWwgTGlnaHQiKSBhcyBMaWdodDsKCS8vaWYgKGxpZ2h0ICE9IG51bGwpCgkvLwlsaWdodC5FbmFibGVkID0gc2VuZGVyLkFjdGl2YXRlZDsKfQo=")]
public class DynamicClass2C6E39924BF06E816E8EE5B17C2EDDCE731166CFD51EE3FC0750B52AD661EEF4
{
    public Dream.CSharpScript Owner;
    public void Button_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        var scene = sender.ParentScene;
        // Get object type.
        var resourceName = @"Samples\Starter Content\Models\Sci-fi Box\Sci-fi Box.objectinspace";
        var boxType = MetadataManager.GetType(resourceName);
        if (boxType == null)
        {
            Log.Warning("Object type is null.");
            return;
        }

        // Create the object without enabling.
        var box = (MeshInSpace)scene.CreateComponent(boxType, enabled: false);
        //var obj = scene.CreateComponent<MeshInSpace>(enabled: false);
        // Set initial position.
        var random = new FastRandom();
        box.Transform = new Transform(new Vector3(2 + random.Next(0.0, 4.0), 8 + random.Next(0.0, 4.0), 10 + random.Next(0.0, 4.0)), new Angles(random.Next(360.0), random.Next(360.0), random.Next(360.0)));
        // Enable the object in the scene.
        box.Enabled = true;
    //var light = scene.GetComponent("Directional Light") as Light;
    //if (light != null)
    //	light.Enabled = sender.Activated;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgUmVndWxhdG9yX1ZhbHVlQ2hhbmdlZChEcmVhbS5SZWd1bGF0b3Igb2JqKQp7Cgl2YXIgc2NlbmUgPSBvYmouUGFyZW50U2NlbmU7CgoJLy9jaGFuZ2UgdGhlIGNvbG9yIG9mIHRoZSBsaWdodAoJdmFyIGxpZ2h0ID0gc2NlbmUuR2V0Q29tcG9uZW50KCJEaXJlY3Rpb25hbCBMaWdodCIpIGFzIExpZ2h0OwoJaWYgKGxpZ2h0ICE9IG51bGwpCgkJbGlnaHQuQ29sb3IgPSBuZXcgQ29sb3JWYWx1ZSgxLjAsIDEuMCwgMS4wIC0gb2JqLlZhbHVlKTsKfQo=")]
public class DynamicClass88E9F162853A7D17ED4987D6F869732254242B6CFD24C9270DC9009A12708DB6
{
    public Dream.CSharpScript Owner;
    public void Regulator_ValueChanged(Dream.Regulator obj)
    {
        var scene = obj.ParentScene;
        //change the color of the light
        var light = scene.GetComponent("Directional Light") as Light;
        if (light != null)
            light.Color = new ColorValue(1.0, 1.0, 1.0 - obj.Value);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uX0NsaWNrKERyZWFtLkJ1dHRvbjNEIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvcikKewoJdmFyIHNjZW5lID0gc2VuZGVyLlBhcmVudFNjZW5lOwoKCXZhciBsaWdodCA9IHNjZW5lLkdldENvbXBvbmVudCgiQW1iaWVudCBMaWdodCIpIGFzIExpZ2h0OwoJaWYgKGxpZ2h0ICE9IG51bGwpCgkJbGlnaHQuRW5hYmxlZCA9IHNlbmRlci5BY3RpdmF0ZWQ7CQp9Cg==")]
public class DynamicClass4900AB472C28B878A5FB31260027FBDA8B9E6CEE01791673FB8E060175375E08
{
    public Dream.CSharpScript Owner;
    public void Button_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        var scene = sender.ParentScene;
        var light = scene.GetComponent("Ambient Light") as Light;
        if (light != null)
            light.Enabled = sender.Activated;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uRG9vcl9DbGljayhEcmVhbS5CdXR0b24zRCBzZW5kZXIsIERyZWFtLkNvbXBvbmVudCBpbml0aWF0b3IpCnsKCXZhciBzY2VuZSA9IHNlbmRlci5QYXJlbnRTY2VuZTsKCgkvL2NoZWNrIGtleSBpbiBpbnZlbnRvcnkKCXsKCQkvL2dldCBhIGNoYXJhY3RlciBvZiB0aGUgcGxheWVyCgkJdmFyIHBsYXllckNoYXJhY3RlciA9IGluaXRpYXRvciBhcyBDaGFyYWN0ZXIyRDsKCQlpZiAocGxheWVyQ2hhcmFjdGVyID09IG51bGwpCgkJewoJCQlMb2cuV2FybmluZygicGxheWVyQ2hhcmFjdGVyIGlzIG51bGwuIik7CgkJCXJldHVybjsKCQl9CgoJCS8vY2hlY2tzIHBsYXllcidzIGNoYXJhY3RlciBoYXMgYSBrZXkKCQl2YXIgaXRlbSA9IHBsYXllckNoYXJhY3Rlci5HZXRJdGVtQnlSZXNvdXJjZU5hbWUoQCJDb250ZW50XEl0ZW1zIDJEXERyZWFtXEtleVxLZXkuaXRlbTJkdHlwZSIpOwoJCWlmIChpdGVtID09IG51bGwpCgkJewoJCQlTY3JlZW5NZXNzYWdlcy5BZGQoIllvdSBkb24ndCBoYXZlIHRoZSBrZXkuIik7CgkJCXJldHVybjsKCQl9Cgl9CgoJLy9kaXNhYmxlIGRvb3IKCXZhciBib3ggPSBzY2VuZS5HZXRDb21wb25lbnQoIkJveCBEb29yIik7CglpZiAoYm94ICE9IG51bGwpCgkJYm94LkVuYWJsZWQgPSBmYWxzZTsKfQo=")]
public class DynamicClassD7C95238C666DE6C362C3798BDF4F6950FEEDB5AB52025D62DF800BD789A4D2A
{
    public Dream.CSharpScript Owner;
    public void ButtonDoor_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        var scene = sender.ParentScene;
        //check key in inventory
        {
            //get a character of the player
            var playerCharacter = initiator as Character2D;
            if (playerCharacter == null)
            {
                Log.Warning("playerCharacter is null.");
                return;
            }

            //checks player's character has a key
            var item = playerCharacter.GetItemByResourceName(@"Content\Items 2D\Dream\Key\Key.item2dtype");
            if (item == null)
            {
                ScreenMessages.Add("You don't have the key.");
                return;
            }
        }

        //disable door
        var box = scene.GetComponent("Box Door");
        if (box != null)
            box.Enabled = false;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgUmVndWxhdG9yX1ZhbHVlQ2hhbmdlZChEcmVhbS5SZWd1bGF0b3Igb2JqKQp7Cgl2YXIgc2NlbmUgPSBvYmouUGFyZW50U2NlbmU7CgoJdmFyIG1lc2hJblNwYWNlID0gc2NlbmUuR2V0Q29tcG9uZW50KCJHcm91bmQiKSBhcyBNZXNoSW5TcGFjZTsKCWlmIChtZXNoSW5TcGFjZSAhPSBudWxsKQoJCW1lc2hJblNwYWNlLkNvbG9yID0gbmV3IENvbG9yVmFsdWUoMS4wIC0gb2JqLlZhbHVlLCAxLjAsIDEuMCAtIG9iai5WYWx1ZSk7Cn0K")]
public class DynamicClass550AB7F3A9880B839A14A3C3F9C3F646665370CF5B9146DAAEBA5EB725294D44
{
    public Dream.CSharpScript Owner;
    public void Regulator_ValueChanged(Dream.Regulator obj)
    {
        var scene = obj.ParentScene;
        var meshInSpace = scene.GetComponent("Ground") as MeshInSpace;
        if (meshInSpace != null)
            meshInSpace.Color = new ColorValue(1.0 - obj.Value, 1.0, 1.0 - obj.Value);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgU2Vuc29yMkRfT2JqZWN0RW50ZXIoRHJlYW0uU2Vuc29yMkQgc2VuZGVyLCBEcmVhbS5PYmplY3RJblNwYWNlIG9iaikKewoJU2NyZWVuTWVzc2FnZXMuQWRkKCJUaGUgY2hhcmFjdGVyIGlzIGlkZW50aWZpZWQgYnkgdGhlIHNlbnNvci4iKTsKfQo=")]
public class DynamicClassCBDA5ED6A21AB63CFF8B3074D2C2FF9759D746C854322D1AA1EF2F100F5D2B14
{
    public Dream.CSharpScript Owner;
    public void Sensor2D_ObjectEnter(Dream.Sensor2D sender, Dream.ObjectInSpace obj)
    {
        ScreenMessages.Add("The character is identified by the sensor.");
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uX0NsaWNrKERyZWFtLkJ1dHRvbjNEIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvcikKewoJLy9wdXQgY2hhcmFjdGVycyB0byBmcmVlIHNlYXRzCgoJdmFyIHNjZW5lID0gc2VuZGVyLlBhcmVudFNjZW5lOwoJdmFyIGdhbWVNb2RlID0gKEdhbWVNb2RlKXNjZW5lLkdldEdhbWVNb2RlKCk7Cgl2YXIgcGxheWVyQ2hhcmFjdGVyID0gaW5pdGlhdG9yIGFzIENoYXJhY3RlcjsKCWlmKHBsYXllckNoYXJhY3RlciA9PSBudWxsKQoJCXJldHVybjsKCQoJZm9yZWFjaCAodmFyIHZlaGljbGUgaW4gc2NlbmUuR2V0Q29tcG9uZW50czxWZWhpY2xlPigpKQoJewoJCWRvCgkJewoJCQkvL2ZpbmQgYSBmcmVlIHNlYXQKCQkJdmFyIHNlYXRJbmRleCA9IHZlaGljbGUuR2V0RnJlZVNlYXQoKTsKCQkJaWYgKHNlYXRJbmRleCA9PSAtMSkKCQkJCWJyZWFrOwoKCQkJLy9jcmVhdGUgYSBuZXcgY2hhcmFjdGVyIHdpdGggdGhlIHR5cGUgb2YgdGhlIHBsYXllciBjaGFyYWN0ZXIKCQkJdmFyIGNoYXJhY3RlciA9IHNjZW5lLkNyZWF0ZUNvbXBvbmVudDxDaGFyYWN0ZXI+KGVuYWJsZWQ6IGZhbHNlKTsKCQkJY2hhcmFjdGVyLkNoYXJhY3RlclR5cGUgPSBwbGF5ZXJDaGFyYWN0ZXIuQ2hhcmFjdGVyVHlwZTsKCQkJY2hhcmFjdGVyLkVuYWJsZWQgPSB0cnVlOwoKCQkJLy9wdXQgdG8gdGhlIHNlYXQKCQkJdmVoaWNsZS5QdXRPYmplY3RUb1NlYXQoZ2FtZU1vZGUsIHNlYXRJbmRleCwgY2hhcmFjdGVyKTsKCQl9CgkJd2hpbGUgKHRydWUpOwoJfQp9Cg==")]
public class DynamicClass76754A64C579E96A8C8ECAE95378CC2B16627717F367815C4B8372305EE88967
{
    public Dream.CSharpScript Owner;
    public void Button_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        //put characters to free seats
        var scene = sender.ParentScene;
        var gameMode = (GameMode)scene.GetGameMode();
        var playerCharacter = initiator as Character;
        if (playerCharacter == null)
            return;
        foreach (var vehicle in scene.GetComponents<Vehicle>())
        {
            do
            {
                //find a free seat
                var seatIndex = vehicle.GetFreeSeat();
                if (seatIndex == -1)
                    break;
                //create a new character with the type of the player character
                var character = scene.CreateComponent<Character>(enabled: false);
                character.CharacterType = playerCharacter.CharacterType;
                character.Enabled = true;
                //put to the seat
                vehicle.PutObjectToSeat(gameMode, seatIndex, character);
            }
            while (true);
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgX1VwZGF0ZUV2ZW50KERyZWFtLkNvbXBvbmVudCBzZW5kZXIsIGZsb2F0IGRlbHRhKQp7Cgl2YXIgb2JqZWN0MSA9IHNlbmRlci5Db21wb25lbnRzWyJTcGhlcmUiXSBhcyBNZXNoSW5TcGFjZTsKCWlmKG9iamVjdDEgIT0gbnVsbCkKCQlvYmplY3QxLkNvbG9yID0gbmV3IENvbG9yVmFsdWUoMC41LCAwLjc1ICsgTWF0aC5TaW4oVGltZS5DdXJyZW50KSAqIDAuMjUsIDAuNSk7CgoJdmFyIG1hdGVyaWFsMiA9IHNlbmRlci5Db21wb25lbnRzWyJCb3hcXE1hdGVyaWFsIl0gYXMgTWF0ZXJpYWw7CglpZihtYXRlcmlhbDIgIT0gbnVsbCkKCQltYXRlcmlhbDIuRW1pc3NpdmUgPSBuZXcgQ29sb3JWYWx1ZVBvd2VyZWQoMCwgKDEuMCArIE1hdGguU2luKFRpbWUuQ3VycmVudCkpICogNSwgMCk7CgkJCgl2YXIgbWF0ZXJpYWwzID0gc2VuZGVyLkNvbXBvbmVudHNbIkN5bGluZGVyXFxNYXRlcmlhbCJdIGFzIE1hdGVyaWFsOwoJaWYobWF0ZXJpYWwzICE9IG51bGwpCgkJbWF0ZXJpYWwzLlByb3BlcnR5U2V0KCJNdWx0aXBsaWVyIiwgbmV3IENvbG9yVmFsdWUoMSwgMSwgMS4wICsgKDEuMCArIE1hdGguU2luKFRpbWUuQ3VycmVudCkpICogNSkpOwp9Cg==")]
public class DynamicClass8A6861A38E321A50F2C4FE09241B14588E2EC6260513C532A932AD12CFBAA289
{
    public Dream.CSharpScript Owner;
    public void _UpdateEvent(Dream.Component sender, float delta)
    {
        var object1 = sender.Components["Sphere"] as MeshInSpace;
        if (object1 != null)
            object1.Color = new ColorValue(0.5, 0.75 + Math.Sin(Time.Current) * 0.25, 0.5);
        var material2 = sender.Components["Box\\Material"] as Material;
        if (material2 != null)
            material2.Emissive = new ColorValuePowered(0, (1.0 + Math.Sin(Time.Current)) * 5, 0);
        var material3 = sender.Components["Cylinder\\Material"] as Material;
        if (material3 != null)
            material3.PropertySet("Multiplier", new ColorValue(1, 1, 1.0 + (1.0 + Math.Sin(Time.Current)) * 5));
    }
}

[CSharpScriptGeneratedAttribute("ZG91YmxlIE1ldGhvZCgpCnsKCXJldHVybiAtRW5naW5lQXBwLkVuZ2luZVRpbWUgLyA1Owp9Cg==")]
public class DynamicClassF465467C4CD278724A48D60460E9E95FFAFC5CD6C0687D6E088EB77C7475950B
{
    public Dream.CSharpScript Owner;
    double Method()
    {
        return -EngineApp.EngineTime / 5;
    }
}

[CSharpScriptGeneratedAttribute("UXVhdGVybmlvbiBHZXRSb3RhdGlvbk9mZnNldCgpCnsKICAgIHZhciBzcGVlZCA9IC0wLjE7CiAgICB2YXIgbWF0ID0gTWF0cml4My5Gcm9tUm90YXRlQnlYKEVuZ2luZUFwcC5FbmdpbmVUaW1lICogc3BlZWQpOwogICAgcmV0dXJuIG1hdC5Ub1F1YXRlcm5pb24oKTsKfQ==")]
public class DynamicClass563517FC8ACE2898931CFF4AB12DA7F36758D3DB260769BF24436B5515203DB2
{
    public Dream.CSharpScript Owner;
    Quaternion GetRotationOffset()
    {
        var speed = -0.1;
        var mat = Matrix3.FromRotateByX(EngineApp.EngineTime * speed);
        return mat.ToQuaternion();
    }
}

[CSharpScriptGeneratedAttribute("Ly9zdGF0aWMgYm9vbCBwcm9jZXNzZWQ7Cgp2b2lkIENyZWF0ZU9ic3RhY2xlKFNjZW5lIHNjZW5lLCBWZWN0b3IyIHBvc2l0aW9uLCBSYWRpYW4gcm90YXRpb24sIFZlY3RvcjIgZGltZW5zaW9ucyApCnsKCXZhciBtZXNoSW5TcGFjZSA9IHNjZW5lLkNyZWF0ZUNvbXBvbmVudDxNZXNoSW5TcGFjZT4oZW5hYmxlZDogZmFsc2UsIHNldFVuaXF1ZU5hbWU6IHRydWUpOwoJbWVzaEluU3BhY2UuVHJhbnNmb3JtID0gbmV3IFRyYW5zZm9ybSggbmV3IFZlY3RvcjMoIHBvc2l0aW9uLCAwLjUgKSwgUXVhdGVybmlvbi5Gcm9tUm90YXRlQnlaKCByb3RhdGlvbiApICk7CQkKCW1lc2hJblNwYWNlLkNvbGxpc2lvbiA9IHRydWU7CgoJdmFyIG1lc2ggPSBtZXNoSW5TcGFjZS5DcmVhdGVDb21wb25lbnQ8TWVzaD4oKTsKCW1lc2guTmFtZSA9ICJNZXNoIjsKCgl2YXIgZ2VvbWV0cnkgPSBtZXNoLkNyZWF0ZUNvbXBvbmVudDxNZXNoR2VvbWV0cnlfQm94PigpOwoJZ2VvbWV0cnkuTmFtZSA9ICJNZXNoIEdlb21ldHJ5IjsKCWdlb21ldHJ5LkRpbWVuc2lvbnMgPSBuZXcgVmVjdG9yMyhkaW1lbnNpb25zLCAxKTsKCgltZXNoSW5TcGFjZS5NZXNoID0gUmVmZXJlbmNlVXRpbGl0eS5NYWtlVGhpc1JlZmVyZW5jZShtZXNoSW5TcGFjZSwgbWVzaCk7CgoJbWVzaEluU3BhY2UuUmVwbGFjZU1hdGVyaWFsID0gUmVmZXJlbmNlVXRpbGl0eS5NYWtlUmVmZXJlbmNlKCJCYXNlXFxNYXRlcmlhbHNcXEdyZWVuLm1hdGVyaWFsIik7CgkKCW1lc2hJblNwYWNlLkVuYWJsZWQgPSB0cnVlOwp9Cgp2b2lkIENyZWF0ZUNoZWNrcG9pbnQoU2NlbmUgc2NlbmUsIFZlY3RvcjIgZnJvbSwgVmVjdG9yMiB0bywgaW50IGluZGV4ICkKewoJZm9yIChpbnQgbiA9IDA7IG4gPCAyO24rKykKCXsKCQl2YXIgbWVzaEluU3BhY2UgPSBzY2VuZS5DcmVhdGVDb21wb25lbnQ8TWVzaEluU3BhY2U+KCk7CgkJbWVzaEluU3BhY2UuTmFtZSA9ICJDaGVja3BvaW50ICIgKyAoaW5kZXggKyAxKS5Ub1N0cmluZygpICsgIiAiICsgKG4gKyAxKS5Ub1N0cmluZygpOwoJCW1lc2hJblNwYWNlLkNvbGxpc2lvbiA9IHRydWU7CgoJCW1lc2hJblNwYWNlLlRyYW5zZm9ybSA9IG5ldyBUcmFuc2Zvcm0obmV3IFZlY3RvcjMobiA9PSAwID8gZnJvbSA6IHRvLCAyLjUpKTsKCgkJdmFyIG1lc2ggPSBtZXNoSW5TcGFjZS5DcmVhdGVDb21wb25lbnQ8TWVzaD4oKTsKCQltZXNoLk5hbWUgPSAiTWVzaCI7CgoJCXZhciBnZW9tZXRyeSA9IG1lc2guQ3JlYXRlQ29tcG9uZW50PE1lc2hHZW9tZXRyeV9DeWxpbmRlcj4oKTsKCQlnZW9tZXRyeS5OYW1lID0gIk1lc2ggR2VvbWV0cnkiOwoJCWdlb21ldHJ5LlJhZGl1cyA9IDAuMjU7CgkJZ2VvbWV0cnkuSGVpZ2h0ID0gNTsKCQoJCW1lc2hJblNwYWNlLk1lc2ggPSBSZWZlcmVuY2VVdGlsaXR5Lk1ha2VUaGlzUmVmZXJlbmNlKG1lc2hJblNwYWNlLCBtZXNoKTsKCQoJCW1lc2hJblNwYWNlLlJlcGxhY2VNYXRlcmlhbCA9IFJlZmVyZW5jZVV0aWxpdHkuTWFrZVJlZmVyZW5jZSgiQmFzZVxcTWF0ZXJpYWxzXFxCbGFjay5tYXRlcmlhbCIpOwoJCQoJCW1lc2hJblNwYWNlLkVuYWJsZWQgPSB0cnVlOwoJfQkKCQoJLy9hZGQgbGluZSBiZXR3ZWVuIHBvc2l0aW9ucyBvbiB0aGUgZ3JvdW5kCgl7CgkJdmFyIG1lc2hPYmplY3QgPSBzY2VuZS5DcmVhdGVDb21wb25lbnQ8TWVzaEluU3BhY2U+KCk7CgkJbWVzaE9iamVjdC5OYW1lID0gIkNoZWNrcG9pbnQgIiArIChpbmRleCArIDEpLlRvU3RyaW5nKCkgKyAiIDMiOwoJCQoJCXZhciBwb3NpdGlvbiA9IChuZXcgVmVjdG9yMyhmcm9tLCAwKSArIG5ldyBWZWN0b3IzKHRvLCAwKSkgLyAyICsgbmV3IFZlY3RvcjMoMCwgMCwgMC4wMTUpOwoJCXZhciByb3RhdGlvbiA9IFF1YXRlcm5pb24uRnJvbURpcmVjdGlvblpBeGlzVXAobmV3IFZlY3RvcjModG8gLSBmcm9tLCAwKSk7CgkJbWVzaE9iamVjdC5UcmFuc2Zvcm0gPSBuZXcgVHJhbnNmb3JtKCBwb3NpdGlvbiwgcm90YXRpb24gKTsKCQltZXNoT2JqZWN0LlJlcGxhY2VNYXRlcmlhbCA9IG5ldyBSZWZlcmVuY2VOb1ZhbHVlKCBAIkJhc2VcTWF0ZXJpYWxzXFdoaXRlLm1hdGVyaWFsIiApOwoKCQl2YXIgbWVzaCA9IG1lc2hPYmplY3QuQ3JlYXRlQ29tcG9uZW50PE1lc2g+KCk7CgkJbWVzaC5OYW1lID0gIk1lc2giOwoJCW1lc2hPYmplY3QuTWVzaCA9IG5ldyBSZWZlcmVuY2VOb1ZhbHVlKCAidGhpczokTWVzaCIgKTsKCgkJdmFyIHNoYXBlID0gbWVzaC5DcmVhdGVDb21wb25lbnQ8TWVzaEdlb21ldHJ5X0JveD4oKTsKCQlzaGFwZS5EaW1lbnNpb25zID0gbmV3IFZlY3RvcjMoICggdG8gLSBmcm9tICkuTGVuZ3RoKCksIDAuNSwgMC4wMyApOwoKCQkvL29iai5NZXNoT2JqZWN0cy5BZGQoIG1lc2hPYmplY3QgKTsKCX0KCgkvL2FkZCBiZWFtIGJldHdlZW4gcG9zaXRpb25zIG9uIHRoZSBhaXIKCXsKCQl2YXIgbWVzaE9iamVjdCA9IHNjZW5lLkNyZWF0ZUNvbXBvbmVudDxNZXNoSW5TcGFjZT4oKTsKCQltZXNoT2JqZWN0Lk5hbWUgPSAiQ2hlY2twb2ludCAiICsgKGluZGV4ICsgMSkuVG9TdHJpbmcoKSArICIgNCI7CgkJCgkJdmFyIHBvc2l0aW9uID0gKG5ldyBWZWN0b3IzKGZyb20sIDApICsgbmV3IFZlY3RvcjModG8sIDApKSAvIDIgKyBuZXcgVmVjdG9yMygwLCAwLCA1KTsKCQl2YXIgcm90YXRpb24gPSBRdWF0ZXJuaW9uLkZyb21EaXJlY3Rpb25aQXhpc1VwKG5ldyBWZWN0b3IzKHRvIC0gZnJvbSwgMCkpOwoJCW1lc2hPYmplY3QuVHJhbnNmb3JtID0gbmV3IFRyYW5zZm9ybSggcG9zaXRpb24sIHJvdGF0aW9uICk7CgkJbWVzaE9iamVjdC5SZXBsYWNlTWF0ZXJpYWwgPSBuZXcgUmVmZXJlbmNlTm9WYWx1ZSggQCJCYXNlXE1hdGVyaWFsc1xCbGFjay5tYXRlcmlhbCIgKTsKCgkJdmFyIG1lc2ggPSBtZXNoT2JqZWN0LkNyZWF0ZUNvbXBvbmVudDxNZXNoPigpOwoJCW1lc2guTmFtZSA9ICJNZXNoIjsKCQltZXNoT2JqZWN0Lk1lc2ggPSBuZXcgUmVmZXJlbmNlTm9WYWx1ZSggInRoaXM6JE1lc2giICk7CgoJCXZhciBzaGFwZSA9IG1lc2guQ3JlYXRlQ29tcG9uZW50PE1lc2hHZW9tZXRyeV9Cb3g+KCk7CgkJc2hhcGUuRGltZW5zaW9ucyA9IG5ldyBWZWN0b3IzKCAoIHRvIC0gZnJvbSApLkxlbmd0aCgpLCAwLjUsIDAuMSApOwoKCQkvL29iai5NZXNoT2JqZWN0cy5BZGQoIG1lc2hPYmplY3QgKTsKCX0KfQoKCnB1YmxpYyB2b2lkIF9FbmFibGVkSW5IaWVyYXJjaHlDaGFuZ2VkKERyZWFtLkNvbXBvbmVudCBvYmopCnsKCS8vdG8gcmVzdG9yZSBvdGhlciAyIHNjZW5lcwoJCgkvKgoJaWYgKG9iai5HZXRDb21wb25lbnQoIk1lc2hJblNwYWNlIDEiKSAhPSBudWxsKQoJCXJldHVybjsKCglpZiAob2JqLkVuYWJsZWRJbkhpZXJhcmNoeSAmJiAhcHJvY2Vzc2VkKQoJewoJCXByb2Nlc3NlZCA9IHRydWU7CgoJCWludFtdIG9ic3RhY2xlcyA9IG51bGw7CgkJaW50W10gY2hlY2twb2ludHMgPSBudWxsOwoKCQlpZiggc2NlbmVOYW1lID09IEltcGxlbWVudGF0aW9uLlNjZW5lTmFtZUVudW0uU25ha2UgKQoJCXsKCQkJb2JzdGFjbGVzID0KCQkJWwoJCQkJNiwgOCwgMTYsIDgsCgkJCQkxNiwgOCwgMTcsIDcsCgkJCQkxNywgNywgMTcsIDQsCgkJCQkxNywgNCwgMTYsIDMsCgkJCQkxNiwgMywgMTMsIDMsCgkJCQkxMywgMywgMTMsIDYsCgkJCQkxMywgNiwgMTIsIDcsCgkJCQkxMiwgNywgNywgNywKCQkJCTcsIDcsIDYsIDYsCgkJCQk2LCA2LCA2LCA0LAoJCQkJNiwgNCwgNSwgMywKCQkJCTUsIDMsIDQsIDQsCgkJCQk0LCA0LCA0LCAxMSwKCQkJCTQsIDExLCAzLCAxMiwKCQkJCTMsIDEyLCAzLCAxNiwKCQkJCTMsIDE2LCA1LCAxOCwKCQkJCTUsIDE4LCA5LCAxOCwKCQkJCTksIDE4LCAxMSwgMTYsCgkJCQkxMSwgMTYsIDE3LCAxNiwKCQkJCTE3LCAxNiwgMTcsIDE1LAoJCQkJMTcsIDE1LCA3LCAxNSwKCQkJCTcsIDE1LCA1LCAxMywKCQkJCTUsIDEzLCA1LCA5LAoJCQkJNSwgOSwgNiwgOCwKCgkJCQk3LCAxMiwgMTcsIDEyLAoJCQkJMTcsIDEyLCAyMCwgOSwKCQkJCTIwLCA5LCAyMCwgMywKCQkJCTIwLCAzLCAxNywgMCwKCQkJCTE3LCAwLCAxMSwgMCwKCQkJCTExLCAwLCAxMCwgMSwKCQkJCTEwLCAxLCAxMCwgNCwKCQkJCTEwLCA0LCA5LCA0LAoJCQkJOSwgNCwgOSwgMSwKCQkJCTksIDEsIDgsIDAsCgkJCQk4LCAwLCAzLCAwLAoJCQkJMywgMCwgMCwgMywKCQkJCTAsIDMsIDAsIDEwLAoJCQkJMCwgMTAsIDEsIDExLAoJCQkJMSwgMTEsIDEsIDE3LAoJCQkJMSwgMTcsIDQsIDIwLAoJCQkJNCwgMjAsIDE4LCAyMCwKCQkJCTE4LCAyMCwgMjAsIDE4LAoJCQkJMjAsIDE4LCAyMCwgMTUsCgkJCQkyMCwgMTUsIDE4LCAxMywKCQkJCTE4LCAxMywgOCwgMTMsCgkJCQk4LCAxMywgNywgMTIsCgoJCQkJMiwgNSwgMiwgOCwKCgkJCQkxMiwgMTgsIDE4LCAxOAoJCQldOwoKCQkJY2hlY2twb2ludHMgPQoJCQlbCgkJCQkxMCwgMTIsIDEwLCA4LAoJCQkJNSwgMCwgNSwgMywKCQkJCTksIDIwLCA5LCAxOAoJCQldOwoJCX0KCQllbHNlIGlmKCBzY2VuZU5hbWUgPT0gSW1wbGVtZW50YXRpb24uU2NlbmVOYW1lRW51bS5Gb3JrICkKCQl7CgkJCW9ic3RhY2xlcyA9CgkJCVsKCQkJCTMsIDAsIDE1LCAwLAoJCQkJMTUsIDAsIDIwLCA1LAoJCQkJMjAsIDUsIDIwLCAxNywKCQkJCTIwLCAxNywgMTcsIDIwLAoJCQkJMTcsIDIwLCAxMCwgMjAsCgkJCQkxMCwgMjAsIDYsIDE2LAoJCQkJNiwgMTYsIDQsIDE4LAoJCQkJNCwgMTgsIDIsIDE4LAoJCQkJMiwgMTgsIDAsIDE2LAoJCQkJMCwgMTYsIDAsIDMsCgkJCQkwLCAzLCAzLCAwLAoKCQkJCTE2LCA1LCAxNywgNiwKCQkJCTE3LCA2LCAxNywgMTYsCgkJCQkxNywgMTYsIDE1LCAxOCwKCQkJCTE1LCAxOCwgMTEsIDE4LAoJCQkJMTEsIDE4LCAxMCwgMTcsCgkJCQkxMCwgMTcsIDE0LCAxNywKCQkJCTE0LCAxNywgMTUsIDE2LAoJCQkJMTUsIDE2LCAxNSwgMTQsCgkJCQkxNSwgMTQsIDEzLCAxMiwKCQkJCTEzLCAxMiwgMTMsIDEwLAoJCQkJMTMsIDEwLCAxNiwgNywKCQkJCTE2LCA3LCAxNiwgNSwKCgkJCQk3LCA0LCAxMywgNCwKCQkJCTEzLCA0LCAxNCwgNSwKCQkJCTE0LCA1LCAxNCwgNiwKCQkJCTE0LCA2LCAxMSwgOSwKCQkJCTExLCA5LCAxMSwgMTMsCgkJCQkxMSwgMTMsIDEyLCAxNCwgLy8xMSwgMTMsIDEzLCAxNSwKCQkJCTEyLCAxNCwgMTIsIDE1LAoJCQkJMTIsIDE1LCAxMCwgMTUsIC8vMTMsIDE1LCAxMCwgMTUsCgkJCQkxMCwgMTUsIDksIDE0LAoJCQkJOSwgMTQsIDksIDksCgkJCQk5LCA5LCA2LCA2LAoJCQkJNiwgNiwgNywgNSwKCQkJCTcsIDUsIDcsIDMsCgkJCQk3LCAzLCA2LCAyLAoJCQkJLy82LCAyLCA1LCAyLAoKCQkJCTMsIDE1LCAzLCA1LAoJCQkJMywgNSwgNCwgNCwKCQkJCTQsIDQsIDUsIDQsCgkJCQk1LCA0LCA0LCA1LAoJCQkJNCwgNSwgNCwgNywKCQkJCTQsIDcsIDcsIDEwLAoJCQkJNywgMTAsIDcsIDEzLAoJCQkJNywgMTMsIDQsIDEzLAoJCQkJNCwgMTMsIDMsIDE0CgkJCV07CgoJCQljaGVja3BvaW50cyA9CgkJCVsKCQkJCTEyLCA0LCAxMiwgMCwKCQkJCTEwLCAxNSwgOCwgMTgKCQkJXTsKCQl9CgoJCXZhciBzY2VuZSA9IChTY2VuZSlvYmo7CgoJCWZvciAoaW50IG4gPSAwOyBuIDwgb2JzdGFjbGVzLkxlbmd0aCAvIDQ7IG4rKykKCQl7CgkJCXZhciB4MSA9IG9ic3RhY2xlc1tuICogNCArIDBdOwoJCQl2YXIgeTEgPSBvYnN0YWNsZXNbbiAqIDQgKyAxXTsKCQkJdmFyIHgyID0gb2JzdGFjbGVzW24gKiA0ICsgMl07CgkJCXZhciB5MiA9IG9ic3RhY2xlc1tuICogNCArIDNdOwoKCQkJdmFyIHBvc2l0aW9uMSA9IG5ldyBWZWN0b3IyKCh4MSAtIDEwKSAqIDUsICh5MSAtIDEwKSAqIDUpOwoJCQl2YXIgcG9zaXRpb24yID0gbmV3IFZlY3RvcjIoKHgyIC0gMTApICogNSwgKHkyIC0gMTApICogNSk7CgoJCQl2YXIgY2VudGVyID0gKHBvc2l0aW9uMSArIHBvc2l0aW9uMikgKiAwLjU7CgkJCXZhciBkaXJlY3Rpb24gPSAocG9zaXRpb24yIC0gcG9zaXRpb24xKS5HZXROb3JtYWxpemUoKTsKCQkJQ3JlYXRlT2JzdGFjbGUoc2NlbmUsIGNlbnRlciwgLU1hdGguQXRhbjIoZGlyZWN0aW9uLlksIGRpcmVjdGlvbi5YKSwgbmV3IFZlY3RvcjIoKHBvc2l0aW9uMiAtIHBvc2l0aW9uMSkuTGVuZ3RoKCkgKyAwLjQsIDEpKTsKCQl9CgoJCWZvciAoaW50IG4gPSAwOyBuIDwgY2hlY2twb2ludHMuTGVuZ3RoIC8gNDsgbisrKQoJCXsKCQkJdmFyIHgxID0gY2hlY2twb2ludHNbbiAqIDQgKyAwXTsKCQkJdmFyIHkxID0gY2hlY2twb2ludHNbbiAqIDQgKyAxXTsKCQkJdmFyIHgyID0gY2hlY2twb2ludHNbbiAqIDQgKyAyXTsKCQkJdmFyIHkyID0gY2hlY2twb2ludHNbbiAqIDQgKyAzXTsKCgkJCXZhciBwb3NpdGlvbjEgPSBuZXcgVmVjdG9yMigoeDEgLSAxMCkgKiA1LCAoeTEgLSAxMCkgKiA1KTsKCQkJdmFyIHBvc2l0aW9uMiA9IG5ldyBWZWN0b3IyKCh4MiAtIDEwKSAqIDUsICh5MiAtIDEwKSAqIDUpOwoKCQkJQ3JlYXRlQ2hlY2twb2ludChzY2VuZSwgcG9zaXRpb24xLCBwb3NpdGlvbjIsIG4pOwoJCX0KCgl9CgkqLwp9Cg==")]
public class DynamicClass83E10E65422F3F6D22E45E64554FE4CE12361FDA5234F772979A105AAB7263EA
{
    public Dream.CSharpScript Owner;
    //static bool processed;
    void CreateObstacle(Scene scene, Vector2 position, Radian rotation, Vector2 dimensions)
    {
        var meshInSpace = scene.CreateComponent<MeshInSpace>(enabled: false, setUniqueName: true);
        meshInSpace.Transform = new Transform(new Vector3(position, 0.5), Quaternion.FromRotateByZ(rotation));
        meshInSpace.Collision = true;
        var mesh = meshInSpace.CreateComponent<Mesh>();
        mesh.Name = "Mesh";
        var geometry = mesh.CreateComponent<MeshGeometry_Box>();
        geometry.Name = "Mesh Geometry";
        geometry.Dimensions = new Vector3(dimensions, 1);
        meshInSpace.Mesh = ReferenceUtility.MakeThisReference(meshInSpace, mesh);
        meshInSpace.ReplaceMaterial = ReferenceUtility.MakeReference("Base\\Materials\\Green.material");
        meshInSpace.Enabled = true;
    }

    void CreateCheckpoint(Scene scene, Vector2 from, Vector2 to, int index)
    {
        for (int n = 0; n < 2; n++)
        {
            var meshInSpace = scene.CreateComponent<MeshInSpace>();
            meshInSpace.Name = "Checkpoint " + (index + 1).ToString() + " " + (n + 1).ToString();
            meshInSpace.Collision = true;
            meshInSpace.Transform = new Transform(new Vector3(n == 0 ? from : to, 2.5));
            var mesh = meshInSpace.CreateComponent<Mesh>();
            mesh.Name = "Mesh";
            var geometry = mesh.CreateComponent<MeshGeometry_Cylinder>();
            geometry.Name = "Mesh Geometry";
            geometry.Radius = 0.25;
            geometry.Height = 5;
            meshInSpace.Mesh = ReferenceUtility.MakeThisReference(meshInSpace, mesh);
            meshInSpace.ReplaceMaterial = ReferenceUtility.MakeReference("Base\\Materials\\Black.material");
            meshInSpace.Enabled = true;
        }

        //add line between positions on the ground
        {
            var meshObject = scene.CreateComponent<MeshInSpace>();
            meshObject.Name = "Checkpoint " + (index + 1).ToString() + " 3";
            var position = (new Vector3(from, 0) + new Vector3(to, 0)) / 2 + new Vector3(0, 0, 0.015);
            var rotation = Quaternion.FromDirectionZAxisUp(new Vector3(to - from, 0));
            meshObject.Transform = new Transform(position, rotation);
            meshObject.ReplaceMaterial = new ReferenceNoValue(@"Base\Materials\White.material");
            var mesh = meshObject.CreateComponent<Mesh>();
            mesh.Name = "Mesh";
            meshObject.Mesh = new ReferenceNoValue("this:$Mesh");
            var shape = mesh.CreateComponent<MeshGeometry_Box>();
            shape.Dimensions = new Vector3((to - from).Length(), 0.5, 0.03);
        //obj.MeshObjects.Add( meshObject );
        }

        //add beam between positions on the air
        {
            var meshObject = scene.CreateComponent<MeshInSpace>();
            meshObject.Name = "Checkpoint " + (index + 1).ToString() + " 4";
            var position = (new Vector3(from, 0) + new Vector3(to, 0)) / 2 + new Vector3(0, 0, 5);
            var rotation = Quaternion.FromDirectionZAxisUp(new Vector3(to - from, 0));
            meshObject.Transform = new Transform(position, rotation);
            meshObject.ReplaceMaterial = new ReferenceNoValue(@"Base\Materials\Black.material");
            var mesh = meshObject.CreateComponent<Mesh>();
            mesh.Name = "Mesh";
            meshObject.Mesh = new ReferenceNoValue("this:$Mesh");
            var shape = mesh.CreateComponent<MeshGeometry_Box>();
            shape.Dimensions = new Vector3((to - from).Length(), 0.5, 0.1);
        //obj.MeshObjects.Add( meshObject );
        }
    }

    public void _EnabledInHierarchyChanged(Dream.Component obj)
    {
    //to restore other 2 scenes
    /*
	if (obj.GetComponent("MeshInSpace 1") != null)
		return;

	if (obj.EnabledInHierarchy && !processed)
	{
		processed = true;

		int[] obstacles = null;
		int[] checkpoints = null;

		if( sceneName == Implementation.SceneNameEnum.Snake )
		{
			obstacles =
			[
				6, 8, 16, 8,
				16, 8, 17, 7,
				17, 7, 17, 4,
				17, 4, 16, 3,
				16, 3, 13, 3,
				13, 3, 13, 6,
				13, 6, 12, 7,
				12, 7, 7, 7,
				7, 7, 6, 6,
				6, 6, 6, 4,
				6, 4, 5, 3,
				5, 3, 4, 4,
				4, 4, 4, 11,
				4, 11, 3, 12,
				3, 12, 3, 16,
				3, 16, 5, 18,
				5, 18, 9, 18,
				9, 18, 11, 16,
				11, 16, 17, 16,
				17, 16, 17, 15,
				17, 15, 7, 15,
				7, 15, 5, 13,
				5, 13, 5, 9,
				5, 9, 6, 8,

				7, 12, 17, 12,
				17, 12, 20, 9,
				20, 9, 20, 3,
				20, 3, 17, 0,
				17, 0, 11, 0,
				11, 0, 10, 1,
				10, 1, 10, 4,
				10, 4, 9, 4,
				9, 4, 9, 1,
				9, 1, 8, 0,
				8, 0, 3, 0,
				3, 0, 0, 3,
				0, 3, 0, 10,
				0, 10, 1, 11,
				1, 11, 1, 17,
				1, 17, 4, 20,
				4, 20, 18, 20,
				18, 20, 20, 18,
				20, 18, 20, 15,
				20, 15, 18, 13,
				18, 13, 8, 13,
				8, 13, 7, 12,

				2, 5, 2, 8,

				12, 18, 18, 18
			];

			checkpoints =
			[
				10, 12, 10, 8,
				5, 0, 5, 3,
				9, 20, 9, 18
			];
		}
		else if( sceneName == Implementation.SceneNameEnum.Fork )
		{
			obstacles =
			[
				3, 0, 15, 0,
				15, 0, 20, 5,
				20, 5, 20, 17,
				20, 17, 17, 20,
				17, 20, 10, 20,
				10, 20, 6, 16,
				6, 16, 4, 18,
				4, 18, 2, 18,
				2, 18, 0, 16,
				0, 16, 0, 3,
				0, 3, 3, 0,

				16, 5, 17, 6,
				17, 6, 17, 16,
				17, 16, 15, 18,
				15, 18, 11, 18,
				11, 18, 10, 17,
				10, 17, 14, 17,
				14, 17, 15, 16,
				15, 16, 15, 14,
				15, 14, 13, 12,
				13, 12, 13, 10,
				13, 10, 16, 7,
				16, 7, 16, 5,

				7, 4, 13, 4,
				13, 4, 14, 5,
				14, 5, 14, 6,
				14, 6, 11, 9,
				11, 9, 11, 13,
				11, 13, 12, 14, //11, 13, 13, 15,
				12, 14, 12, 15,
				12, 15, 10, 15, //13, 15, 10, 15,
				10, 15, 9, 14,
				9, 14, 9, 9,
				9, 9, 6, 6,
				6, 6, 7, 5,
				7, 5, 7, 3,
				7, 3, 6, 2,
				//6, 2, 5, 2,

				3, 15, 3, 5,
				3, 5, 4, 4,
				4, 4, 5, 4,
				5, 4, 4, 5,
				4, 5, 4, 7,
				4, 7, 7, 10,
				7, 10, 7, 13,
				7, 13, 4, 13,
				4, 13, 3, 14
			];

			checkpoints =
			[
				12, 4, 12, 0,
				10, 15, 8, 18
			];
		}

		var scene = (Scene)obj;

		for (int n = 0; n < obstacles.Length / 4; n++)
		{
			var x1 = obstacles[n * 4 + 0];
			var y1 = obstacles[n * 4 + 1];
			var x2 = obstacles[n * 4 + 2];
			var y2 = obstacles[n * 4 + 3];

			var position1 = new Vector2((x1 - 10) * 5, (y1 - 10) * 5);
			var position2 = new Vector2((x2 - 10) * 5, (y2 - 10) * 5);

			var center = (position1 + position2) * 0.5;
			var direction = (position2 - position1).GetNormalize();
			CreateObstacle(scene, center, -Math.Atan2(direction.Y, direction.X), new Vector2((position2 - position1).Length() + 0.4, 1));
		}

		for (int n = 0; n < checkpoints.Length / 4; n++)
		{
			var x1 = checkpoints[n * 4 + 0];
			var y1 = checkpoints[n * 4 + 1];
			var x2 = checkpoints[n * 4 + 2];
			var y2 = checkpoints[n * 4 + 3];

			var position1 = new Vector2((x1 - 10) * 5, (y1 - 10) * 5);
			var position2 = new Vector2((x2 - 10) * 5, (y2 - 10) * 5);

			CreateCheckpoint(scene, position1, position2, n);
		}

	}
	*/
    }
}

[CSharpScriptGeneratedAttribute("dm9pZCBNZXRob2QoKQp7CgkvL3RoZSBzY3JpcHQgbWFrZXMgY29weSBvZiBjaGlsZCBjb21wb25lbnRzIG9mIHRlbXBsYXRlIGJ1aWxkaW5nIHRvIG90aGVyIGJ1aWxkaW5ncyAKCgl2YXIgcmFuZG9tID0gbmV3IEZhc3RSYW5kb20oMCk7CgkKCXZhciBzY2VuZSA9IE93bmVyLkZpbmRQYXJlbnQ8U2NlbmU+KCk7CglpZihzY2VuZSAhPSBudWxsKQoJewoJCXZhciBzb3VyY2UgPSBzY2VuZS5HZXRDb21wb25lbnQ8QnVpbGRpbmc+KCJCdWlsZGluZyIpOwoJCXZhciBkZXN0QnVpbGRpbmdzID0gc2NlbmUuR2V0Q29tcG9uZW50czxCdWlsZGluZz4oKS5XaGVyZShiID0+IGIuTmFtZSAhPSAiQnVpbGRpbmciKS5Ub0FycmF5KCk7CgkJCgkJaWYoc291cmNlICE9IG51bGwgJiYgZGVzdEJ1aWxkaW5ncy5MZW5ndGggIT0gMCkKCQl7CgkJCWZvcmVhY2godmFyIGRlc3QgaW4gZGVzdEJ1aWxkaW5ncykKCQkJewoJCQkJZGVzdC5FbmFibGVkID0gZmFsc2U7CgkJCQlkZXN0LlJlbW92ZUFsbENvbXBvbmVudHMoZmFsc2UpOwoKCQkJCWRlc3QuQnVpbGRpbmdUeXBlID0gUmVmZXJlbmNlVXRpbGl0eS5NYWtlUmVmZXJlbmNlKEAiU2FtcGxlc1xDaXR5IERlbW9cQnVpbGRpbmdzXFR5cGUgMS5idWlsZGluZ3R5cGUiKTsKCQkJCWRlc3QuT2NjbHVkZXIgPSBzb3VyY2UuT2NjbHVkZXI7CgkJCQlkZXN0LlNlZWQgPSByYW5kb20uTmV4dEludGVnZXIoKTsKCgoJCQkJLyoKCQkJCWZvcmVhY2godmFyIGMgaW4gc291cmNlLkdldENvbXBvbmVudHMoKSkKCQkJCXsKCQkJCQlpZihjLkVuYWJsZWQpCgkJCQkJewoJCQkJCQl2YXIgbmV3QyA9IChDb21wb25lbnQpYy5DbG9uZSgpOwoJCQkJCQlkZXN0LkFkZENvbXBvbmVudChuZXdDKTsKCQkJCQl9CgkJCQl9Ki8KCQkJfQoJCQkJCQkKCQkJZm9yZWFjaCh2YXIgZGVzdCBpbiBkZXN0QnVpbGRpbmdzKQoJCQkJZGVzdC5FbmFibGVkID0gdHJ1ZTsKCQl9Cgl9Cn0K")]
public class DynamicClass116CBBFE8C60C52489D28A9D3ADA1060EEBBD4CEC00AD997532B918A435CF0FF
{
    public Dream.CSharpScript Owner;
    void Method()
    {
        //the script makes copy of child components of template building to other buildings 
        var random = new FastRandom(0);
        var scene = Owner.FindParent<Scene>();
        if (scene != null)
        {
            var source = scene.GetComponent<Building>("Building");
            var destBuildings = scene.GetComponents<Building>().Where(b => b.Name != "Building").ToArray();
            if (source != null && destBuildings.Length != 0)
            {
                foreach (var dest in destBuildings)
                {
                    dest.Enabled = false;
                    dest.RemoveAllComponents(false);
                    dest.BuildingType = ReferenceUtility.MakeReference(@"Samples\City Demo\Buildings\Type 1.buildingtype");
                    dest.Occluder = source.Occluder;
                    dest.Seed = random.NextInteger();
                /*
				foreach(var c in source.GetComponents())
				{
					if(c.Enabled)
					{
						var newC = (Component)c.Clone();
						dest.AddComponent(newC);
					}
				}*/
                }

                foreach (var dest in destBuildings)
                    dest.Enabled = true;
            }
        }
    }
}

[CSharpScriptGeneratedAttribute("c3RhdGljIGJvb2wgY3VycmVudEZhckRpc3RhbmNlUmVuZGVyaW5nOwpzdGF0aWMgYm9vbCBjdXJyZW50TmlnaHQ7CnN0YXRpYyBpbnQgY3VycmVudFdlYXRoZXI7CnN0YXRpYyBib29sIGN1cnJlbnRSYW5kb21pemVTdHJlZXRMaWdodENvbG9ycyA9IHRydWU7CnN0YXRpYyBib29sIGN1cnJlbnRNaWNyb3BhcnRpY2xlc0luQWlyOwovL3N0YXRpYyBib29sIGN1cnJlbnRSZWZsZWN0aW9uUHJvYmUgPSB0cnVlOwoKY29uc3QgaW50IFN1bm55ID0gMDsKY29uc3QgaW50IFJhaW5GYWxsaW5nID0gMTsKY29uc3QgaW50IFJhaW5GYWxsZW4gPSAyOwoKdm9pZCBVcGRhdGVGb2dBbmRGYXJDbGlwUGxhbmUoRm9nIGZvZywgQ2FtZXJhIGNhbWVyYSkKewoJZm9nLkVuYWJsZWQgPSBjdXJyZW50V2VhdGhlciA9PSBSYWluRmFsbGluZzsgLy9mb2cuRW5hYmxlZCA9ICFjdXJyZW50TmlnaHQ7Ly8gfHwgY3VycmVudFJhaW47Cglmb2cuRGVuc2l0eSA9IGN1cnJlbnRXZWF0aGVyID09IFJhaW5GYWxsaW5nID8gMC4wMSA6IDAuMDAxOy8vZm9nLkRlbnNpdHkgPSBjdXJyZW50UmFpbiA_IDAuMDEgOiAwLjAwMTsKCglpZiAoY3VycmVudFdlYXRoZXIgPT0gUmFpbkZhbGxpbmcpLy9pZiAoY3VycmVudFJhaW4pCgkJZm9nLkFmZmVjdEJhY2tncm91bmQgPSAxOwoJZWxzZQoJCWZvZy5BZmZlY3RCYWNrZ3JvdW5kID0gY3VycmVudE5pZ2h0ID8gMCA6IDAuNTsKCglpZiAoY3VycmVudE5pZ2h0KQoJCWZvZy5Db2xvciA9IG5ldyBDb2xvclZhbHVlKDAsIDAsIDApOwoJZWxzZQoJCWZvZy5Db2xvciA9IG5ldyBDb2xvclZhbHVlKDAuNDUzOTYwOCwgMC41MTYwMzkyLCAwLjY1ODgyMzUpOwoKCWlmIChmb2cuRW5hYmxlZCAmJiBmb2cuQWZmZWN0QmFja2dyb3VuZCA9PSAxKQoJCWNhbWVyYS5GYXJDbGlwUGxhbmUgPSAzMDA7CgllbHNlCgkJY2FtZXJhLkZhckNsaXBQbGFuZSA9IGN1cnJlbnRGYXJEaXN0YW5jZVJlbmRlcmluZyA_IDIwMDAgOiAxMDAwOwp9Cgp2b2lkIFVwZGF0ZU1pY3JvcGFydGljbGVzSW5BaXIoIENvbXBvbmVudCBzZW5kZXIgKQp7Cgl2YXIgc2NlbmUgPSBzZW5kZXIuUGFyZW50Um9vdDsKCXZhciByZW5kZXJpbmdQaXBlbGluZSA9IHNjZW5lLkdldENvbXBvbmVudDxSZW5kZXJpbmdQaXBlbGluZV9CYXNpYz4oIlJlbmRlcmluZyBQaXBlbGluZSIpOwoJdmFyIGVmZmVjdCA9IHJlbmRlcmluZ1BpcGVsaW5lLkdldENvbXBvbmVudDxSZW5kZXJpbmdFZmZlY3RfTWljcm9wYXJ0aWNsZXNJbkFpcj4oY2hlY2tDaGlsZHJlbjogdHJ1ZSk7CglpZiAoZWZmZWN0ICE9IG51bGwpCgl7CgkJaWYgKGN1cnJlbnRNaWNyb3BhcnRpY2xlc0luQWlyKQoJCXsKCQkJZWZmZWN0LkNvbG9yID0gbmV3IENvbG9yVmFsdWUoMSwgMC43LCAwLjYpOwoJCQkvL2VmZmVjdC5Db2xvciA9IG5ldyBDb2xvclZhbHVlKDEsIDAuOCwgMC41KTsKCQkJZWZmZWN0Lk11bHRpcGxpZXIgPSAwLjAwMTU7CgkJfQoJCWVsc2UKCQl7CgkJCWlmIChjdXJyZW50TmlnaHQpCgkJCXsKCQkJCWVmZmVjdC5Db2xvciA9IG5ldyBDb2xvclZhbHVlKDAuNzUsIDAuNzUsIDEpOwoJCQkJZWZmZWN0Lk11bHRpcGxpZXIgPSAwLjAwMDE1OwoJCQl9CgkJCWVsc2UKCQkJewoJCQkJLy9zaW11bGF0ZSBpbmRpcmVjdCBsaWdodGluZyBieSBtZWFucyBtaWNyb3BhcnRpY2xlcyBpbiBhaXIKCQkJCWVmZmVjdC5Db2xvciA9IG5ldyBDb2xvclZhbHVlKDEsIDAuOCwgMC42MjgpOwoJCQkJLy9lZmZlY3QuQ29sb3IgPSBuZXcgQ29sb3JWYWx1ZSgxLCAwLjgsIDAuNSk7CgkJCQllZmZlY3QuTXVsdGlwbGllciA9IDAuMDAwMzsKCQkJfQoKCQkJLy9lZmZlY3QuQ29sb3IgPSBuZXcgQ29sb3JWYWx1ZSgwLjc1LCAwLjc1LCAxKTsKCQkJLy9lZmZlY3QuTXVsdGlwbGllciA9IDAuMDAwMTU7CgkJfQoJfQp9Cgp2b2lkIFVwZGF0ZUxpZ2h0c0NvbG9yKENvbXBvbmVudCBzZW5kZXIpCnsKCXZhciBsaWdodHMgPSBzZW5kZXIuUGFyZW50Um9vdC5HZXRDb21wb25lbnQoIlN0cmVldCBsaWdodCBsaWdodHMiKTsKCWlmKGxpZ2h0cyAhPSBudWxsKQoJewoJCXZhciByYW5kb20gPSBuZXcgRmFzdFJhbmRvbSgpOwoJCQoJCWZvcmVhY2godmFyIGxpZ2h0IGluIGxpZ2h0cy5HZXRDb21wb25lbnRzPExpZ2h0PigpKQoJCXsKCQkJaWYoY3VycmVudFJhbmRvbWl6ZVN0cmVldExpZ2h0Q29sb3JzKQoJCQl7CgkJCQl2YXIgY29sb3IgPSBsaWdodC5Db2xvci5WYWx1ZTsKCQkJCXZhciBtYXggPSAwLjZmOwoJCQkJY29sb3IuUmVkICs9IHJhbmRvbS5OZXh0KC1tYXgsIG1heCk7CgkJCQljb2xvci5HcmVlbiArPSByYW5kb20uTmV4dCgtbWF4LCBtYXgpOwoJCQkJY29sb3IuQmx1ZSArPSByYW5kb20uTmV4dCgtbWF4LCBtYXgpOwoJCQkJbGlnaHQuQ29sb3IgPSBjb2xvcjsKCQkJfQoJCQllbHNlCgkJCXsKCQkJCWxpZ2h0LkNvbG9yID0gbmV3IENvbG9yVmFsdWUoMSwgMSwgMC43MTEwMTk2KTsKCQkJfQoJCX0KCX0JCn0KCnZvaWQgRXhpdEZyb21WZWhpY2xlKERyZWFtLkdhbWVNb2RlIGdhbWVNb2RlKQp7Cgl2YXIgb2JqID0gZ2FtZU1vZGUuT2JqZWN0Q29udHJvbGxlZEJ5UGxheWVyLlZhbHVlIGFzIFZlaGljbGU7CglpZiAob2JqICE9IG51bGwpCgl7CgkJdmFyIGlucHV0UHJvY2Vzc2luZyA9IG9iai5HZXRDb21wb25lbnQ8VmVoaWNsZUlucHV0UHJvY2Vzc2luZz4oKTsKCQlpZiAoaW5wdXRQcm9jZXNzaW5nICE9IG51bGwpCgkJCWlucHV0UHJvY2Vzc2luZy5FeGl0QWxsT2JqZWN0c0Zyb21WZWhpY2xlKGdhbWVNb2RlKTsKCX0KfQoKdm9pZCBQcm9jZXNzSW5wdXRNZXNzYWdlRXZlbnQoRHJlYW0uR2FtZU1vZGUgc2VuZGVyLCBEcmVhbS5JbnB1dE1lc3NhZ2UgbWVzc2FnZSkKewoJdmFyIGtleURvd24gPSBtZXNzYWdlIGFzIElucHV0TWVzc2FnZUtleURvd247CglpZiAoa2V5RG93biAhPSBudWxsKS8vJiYgIXNlbmRlci5Jc0tleVByZXNzZWQoRUtleXMuQ29udHJvbCkpCgl7CgkJaWYgKGtleURvd24uS2V5ID09IEVLZXlzLkQxKQoJCXsKCQkJdmFyIG1hbmFnZXIgPSBzZW5kZXIuUGFyZW50Um9vdC5HZXRDb21wb25lbnQ8QnVpbGRpbmdNYW5hZ2VyPigpOwoJCQlpZiAobWFuYWdlciAhPSBudWxsKQoJCQl7CgkJCQltYW5hZ2VyLkRpc3BsYXkgPSAhbWFuYWdlci5EaXNwbGF5OwoJCQkJbWFuYWdlci5Db2xsaXNpb24gPSBtYW5hZ2VyLkRpc3BsYXk7CgkJCX0KCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0KCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuRDIpCgkJewoJCQlFeGl0RnJvbVZlaGljbGUoc2VuZGVyKTsKCgkJCXZhciBzeXN0ZW0gPSBzZW5kZXIuUGFyZW50Um9vdC5HZXRDb21wb25lbnQ8VHJhZmZpY1N5c3RlbT4oKTsKCQkJaWYgKHN5c3RlbSAhPSBudWxsKQoJCQkJc3lzdGVtLlBhcmtlZFZlaGljbGVzID0gc3lzdGVtLlBhcmtlZFZlaGljbGVzLlZhbHVlICE9IDAgPyAwIDogMjUwMDsvLzUwMDA7CgkJCW1lc3NhZ2UuSGFuZGxlZCA9IHRydWU7CgkJCXJldHVybjsKCQl9CgkJaWYgKGtleURvd24uS2V5ID09IEVLZXlzLkQzKQoJCXsKCQkJRXhpdEZyb21WZWhpY2xlKHNlbmRlcik7CgoJCQl2YXIgc3lzdGVtID0gc2VuZGVyLlBhcmVudFJvb3QuR2V0Q29tcG9uZW50PFRyYWZmaWNTeXN0ZW0+KCk7CgkJCWlmIChzeXN0ZW0gIT0gbnVsbCkKCQkJCXN5c3RlbS5GbHlpbmdWZWhpY2xlcyA9IHN5c3RlbS5GbHlpbmdWZWhpY2xlcy5WYWx1ZSAhPSAwID8gMCA6IDEwMDsvLzUwMDsKCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0KCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuRDkpCgkJewoJCQl2YXIgc3lzdGVtID0gc2VuZGVyLlBhcmVudFJvb3QuR2V0Q29tcG9uZW50PFRyYWZmaWNTeXN0ZW0+KCk7CgkJCWlmIChzeXN0ZW0gIT0gbnVsbCkKCQkJCXN5c3RlbS5TaW11bGF0ZUR5bmFtaWNPYmplY3RzID0gIXN5c3RlbS5TaW11bGF0ZUR5bmFtaWNPYmplY3RzOwoJCQltZXNzYWdlLkhhbmRsZWQgPSB0cnVlOwoJCQlyZXR1cm47CgkJfQoJCWlmIChrZXlEb3duLktleSA9PSBFS2V5cy5ENCkKCQl7CgkJCUV4aXRGcm9tVmVoaWNsZShzZW5kZXIpOwoKCQkJdmFyIHN5c3RlbSA9IHNlbmRlci5QYXJlbnRSb290LkdldENvbXBvbmVudDxUcmFmZmljU3lzdGVtPigpOwoJCQlpZiAoc3lzdGVtICE9IG51bGwpCgkJCQlzeXN0ZW0uV2Fsa2luZ1BlZGVzdHJpYW5zID0gc3lzdGVtLldhbGtpbmdQZWRlc3RyaWFucy5WYWx1ZSAhPSAwID8gMCA6IDEwMDsKCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0KCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuRDApCgkJewoJCQl2YXIgc3lzdGVtID0gc2VuZGVyLlBhcmVudFJvb3QuR2V0Q29tcG9uZW50PFRyYWZmaWNTeXN0ZW0+KCk7CgkJCWlmIChzeXN0ZW0gIT0gbnVsbCkKCQkJCXN5c3RlbS5XYWxraW5nUGVkZXN0cmlhbnNNYW5hZ2VUYXNrcyA9ICFzeXN0ZW0uV2Fsa2luZ1BlZGVzdHJpYW5zTWFuYWdlVGFza3M7CgkJCW1lc3NhZ2UuSGFuZGxlZCA9IHRydWU7CgkJCXJldHVybjsKCQl9CgkJaWYgKGtleURvd24uS2V5ID09IEVLZXlzLkQ1KQoJCXsKCQkJdmFyIHNjZW5lID0gKFNjZW5lKXNlbmRlci5QYXJlbnRSb290OwoJCQl2YXIgcmVuZGVyaW5nUGlwZWxpbmUgPSBzY2VuZS5HZXRDb21wb25lbnQ8UmVuZGVyaW5nUGlwZWxpbmU+KCJSZW5kZXJpbmcgUGlwZWxpbmUiKTsKCQkJdmFyIHJlZmxlY3Rpb24gPSByZW5kZXJpbmdQaXBlbGluZT8uR2V0Q29tcG9uZW50PFJlbmRlcmluZ0VmZmVjdF9SZWZsZWN0aW9uPihjaGVja0NoaWxkcmVuOiB0cnVlKTsKCQkJdmFyIGZvZyA9IHNjZW5lLkdldENvbXBvbmVudCgiRm9nIikgYXMgRm9nOwoJCQl2YXIgcHJlY2lwaXRhdGlvbiA9IHJlbmRlcmluZ1BpcGVsaW5lPy5HZXRDb21wb25lbnQ8UmVuZGVyaW5nRWZmZWN0X1ByZWNpcGl0YXRpb24+KGNoZWNrQ2hpbGRyZW46IHRydWUpOwoJCQl2YXIgc291bmRTb3VyY2VSYWluID0gc2NlbmUuR2V0Q29tcG9uZW50KCJTb3VuZCBTb3VyY2UgUmFpbiIpIGFzIFNvdW5kU291cmNlOwoJCQl2YXIgY2FtZXJhID0gc2NlbmUuR2V0Q29tcG9uZW50PENhbWVyYT4oIkNhbWVyYSBEZWZhdWx0Iik7CgkJCXZhciBkaXJlY3Rpb25hbExpZ2h0ID0gc2NlbmUuR2V0Q29tcG9uZW50KCJEaXJlY3Rpb25hbCBMaWdodCIpIGFzIExpZ2h0OwoKCQkJY3VycmVudFdlYXRoZXIrKzsKCQkJaWYgKGN1cnJlbnRXZWF0aGVyID4gMikKCQkJCWN1cnJlbnRXZWF0aGVyID0gMDsKCQkJLy9jdXJyZW50UmFpbiA9ICFjdXJyZW50UmFpbjsKCgkJCXRyeQoJCQl7CgkJCQlVcGRhdGVGb2dBbmRGYXJDbGlwUGxhbmUoZm9nLCBjYW1lcmEpOwoKCQkJCXNvdW5kU291cmNlUmFpbi5FbmFibGVkID0gY3VycmVudFdlYXRoZXIgPT0gUmFpbkZhbGxpbmc7CgoJCQkJc2NlbmUuUHJlY2lwaXRhdGlvbkZhbGxpbmcgPSBjdXJyZW50V2VhdGhlciA9PSBSYWluRmFsbGluZyA_IDEgOiAwOwoJCQkJc2NlbmUuUHJlY2lwaXRhdGlvbkZhbGxlbiA9IChjdXJyZW50V2VhdGhlciA9PSBSYWluRmFsbGluZyB8fCBjdXJyZW50V2VhdGhlciA9PSBSYWluRmFsbGVuKSA_IDEgOiAwOwoKCQkJCS8vcHJlY2lwaXRhdGlvbi5FbmFibGVkID0gY3VycmVudFJhaW47CgkJCQkvL3NvdW5kU291cmNlUmFpbi5FbmFibGVkID0gY3VycmVudFJhaW47CgkJCQkvL3NjZW5lLlByZWNpcGl0YXRpb25GYWxsaW5nID0gY3VycmVudFJhaW4gPyAxIDogMDsKCQkJCS8vc2NlbmUuUHJlY2lwaXRhdGlvbkZhbGxlbiA9IGN1cnJlbnRSYWluID8gMSA6IDA7CgoJCQkJLyoKCQkJCQkJCQlpZihjdXJyZW50V2VhdGhlciA9PSBSYWluRmFsbGluZykvL2lmIChjdXJyZW50UmFpbikKCQkJCQkJCQl7CgkJCQkJCQkJCWRpcmVjdGlvbmFsTGlnaHQuTWFzayA9IG5ldyBSZWZlcmVuY2VOb1ZhbHVlKEAiU2FtcGxlc1xDaXR5IERlbW9cU2tpZXNcUmFpbiBjbG91ZHMgbWFza1xSYWluIGNsb3VkcyBtYXNrLmpwZyIpOwoJCQkJCQkJCQlkaXJlY3Rpb25hbExpZ2h0Lk1hc2tUcmFuc2Zvcm0gPSBuZXcgVHJhbnNmb3JtKFZlY3RvcjMuWmVybywgUXVhdGVybmlvbi5JZGVudGl0eSwgbmV3IFZlY3RvcjMoMC4wMDUsIDAuMDA1LCAwLjAwNSkpOwoJCQkJCQkJCX0KCQkJCQkJCQllbHNlCgkJCQkJCQkJewoJCQkJCQkJCQlkaXJlY3Rpb25hbExpZ2h0Lk1hc2sgPSBudWxsOwoJCQkJCQkJCX0KCQkJCSovCgkJCX0KCQkJY2F0Y2ggKEV4Y2VwdGlvbiBlKQoJCQl7CgkJCQlMb2cuV2FybmluZyhlLk1lc3NhZ2UpOwoJCQl9CgoJCQltZXNzYWdlLkhhbmRsZWQgPSB0cnVlOwoJCQlyZXR1cm47CgkJfQoJCWlmIChrZXlEb3duLktleSA9PSBFS2V5cy5ENikKCQl7CgkJCXZhciBzY2VuZSA9IChTY2VuZSlzZW5kZXIuUGFyZW50Um9vdDsKCQkJdmFyIGFtYmllbnRMaWdodCA9IHNjZW5lLkdldENvbXBvbmVudCgiQW1iaWVudCBMaWdodCIpIGFzIExpZ2h0OwoJCQl2YXIgZGlyZWN0aW9uYWxMaWdodCA9IHNjZW5lLkdldENvbXBvbmVudCgiRGlyZWN0aW9uYWwgTGlnaHQiKSBhcyBMaWdodDsKCQkJdmFyIHN0cmVldExpZ2h0TGlnaHRzID0gc2NlbmUuR2V0Q29tcG9uZW50KCJTdHJlZXQgbGlnaHQgbGlnaHRzIik7CgkJCXZhciBza3kgPSBzY2VuZS5HZXRDb21wb25lbnQoIlNreSIpIGFzIFNreTsKCQkJLy92YXIgZGF5U2t5ID0gc2NlbmUuR2V0Q29tcG9uZW50KCJEYXkgc2t5Iik7CgkJCS8vdmFyIG5pZ2h0U2t5ID0gc2NlbmUuR2V0Q29tcG9uZW50KCJOaWdodCBza3kiKTsKCQkJdmFyIGZvZyA9IHNjZW5lLkdldENvbXBvbmVudCgiRm9nIikgYXMgRm9nOwoJCQl2YXIgY2FtZXJhID0gc2NlbmUuR2V0Q29tcG9uZW50PENhbWVyYT4oIkNhbWVyYSBEZWZhdWx0Iik7CgoJCQljdXJyZW50TmlnaHQgPSAhY3VycmVudE5pZ2h0OwoKCQkJdHJ5CgkJCXsKCQkJCXNjZW5lLlRpbWVPZkRheSA9IGN1cnJlbnROaWdodCA_IDAgOiAxMjsKCQkJCWFtYmllbnRMaWdodC5CcmlnaHRuZXNzID0gY3VycmVudE5pZ2h0ID8gMTUwMDAgOiA1MDAwMDsgLy8yNTAwMCA6IDMwMDAwOwoJCQkJZGlyZWN0aW9uYWxMaWdodC5FbmFibGVkID0gIWN1cnJlbnROaWdodDsKCQkJCXN0cmVldExpZ2h0TGlnaHRzLkVuYWJsZWQgPSBjdXJyZW50TmlnaHQ7CgkJCQlza3kuUHJvY2VkdXJhbEF0bW9zcGhlcmUgPSBjdXJyZW50TmlnaHQgPyAwIDogMTsKCgkJCQlza3kuTW9kZSA9IGN1cnJlbnROaWdodCA_IFNreS5Nb2RlRW51bS5Qcm9jZWR1cmFsIDogU2t5Lk1vZGVFbnVtLlJlc291cmNlOwoJCQkJCgkJCQkvL3NreS5Qcm9jZWR1cmFsU3RhcnMgPSBjdXJyZW50TmlnaHQgPyAxIDogMDsKCQkJCS8vc2t5Lk1vZGUgPSBjdXJyZW50TmlnaHQgPyBTa3kuTW9kZUVudW0uUmVzb3VyY2UgOiBTa3kuTW9kZUVudW0uUHJvY2VkdXJhbDsJCQkJCgkJCQkvLy8vc2t5LlByb2NlZHVyYWxJbnRlbnNpdHkgPSBjdXJyZW50TmlnaHQgPyAwIDogMTsKCQkJCS8vLy9kYXlTa3kuRW5hYmxlZCA9ICFjdXJyZW50TmlnaHQ7CgkJCQkvLy8vbmlnaHRTa3kuRW5hYmxlZCA9IGN1cnJlbnROaWdodDsKCQkJCVVwZGF0ZUZvZ0FuZEZhckNsaXBQbGFuZShmb2csIGNhbWVyYSk7CgkJCQlVcGRhdGVNaWNyb3BhcnRpY2xlc0luQWlyKHNlbmRlcik7CgkJCX0KCQkJY2F0Y2ggKEV4Y2VwdGlvbiBlKQoJCQl7CgkJCQlMb2cuV2FybmluZyhlLk1lc3NhZ2UpOwoJCQl9CgoJCQltZXNzYWdlLkhhbmRsZWQgPSB0cnVlOwoJCQlyZXR1cm47CgkJfQoJCWlmIChrZXlEb3duLktleSA9PSBFS2V5cy5EOCkKCQl7CgkJCUV4aXRGcm9tVmVoaWNsZShzZW5kZXIpOwoKCQkJdmFyIHN5c3RlbSA9IHNlbmRlci5QYXJlbnRSb290LkdldENvbXBvbmVudDxUcmFmZmljU3lzdGVtPigpOwoJCQlpZiAoc3lzdGVtICE9IG51bGwpCgkJCXsKCQkJCWlmIChzeXN0ZW0uUGFya2VkVmVoaWNsZXNPYmplY3RNb2RlLlZhbHVlID09IFRyYWZmaWNTeXN0ZW0uT2JqZWN0TW9kZUVudW0uVmVoaWNsZUNvbXBvbmVudCkKCQkJCQlzeXN0ZW0uUGFya2VkVmVoaWNsZXNPYmplY3RNb2RlID0gVHJhZmZpY1N5c3RlbS5PYmplY3RNb2RlRW51bS5TdGF0aWNPYmplY3Q7CgkJCQllbHNlCgkJCQkJc3lzdGVtLlBhcmtlZFZlaGljbGVzT2JqZWN0TW9kZSA9IFRyYWZmaWNTeXN0ZW0uT2JqZWN0TW9kZUVudW0uVmVoaWNsZUNvbXBvbmVudDsKCQkJfQoJCQltZXNzYWdlLkhhbmRsZWQgPSB0cnVlOwoJCQlyZXR1cm47CgkJfQoJCWlmIChrZXlEb3duLktleSA9PSBFS2V5cy5ENykKCQl7CgkJCWN1cnJlbnRGYXJEaXN0YW5jZVJlbmRlcmluZyA9ICFjdXJyZW50RmFyRGlzdGFuY2VSZW5kZXJpbmc7CgoJCQl2YXIgc2NlbmUgPSBzZW5kZXIuUGFyZW50Um9vdDsKCQkJdmFyIHJlbmRlcmluZ1BpcGVsaW5lID0gc2NlbmUuR2V0Q29tcG9uZW50PFJlbmRlcmluZ1BpcGVsaW5lX0Jhc2ljPigiUmVuZGVyaW5nIFBpcGVsaW5lIik7CgkJCXZhciBjYW1lcmEgPSBzY2VuZS5HZXRDb21wb25lbnQ8Q2FtZXJhPigiQ2FtZXJhIERlZmF1bHQiKTsKCQkJdmFyIGZvZyA9IHNjZW5lLkdldENvbXBvbmVudCgiRm9nIikgYXMgRm9nOwoKCQkJLy9jYW1lcmEuRmFyQ2xpcFBsYW5lID0gY3VycmVudEZhckRpc3RhbmNlUmVuZGVyaW5nID8gMjAwMCA6IDEwMDA7CgkJCXJlbmRlcmluZ1BpcGVsaW5lLk1pbmltdW1WaXNpYmxlU2l6ZU9mT2JqZWN0cyA9IGN1cnJlbnRGYXJEaXN0YW5jZVJlbmRlcmluZyA_IDIgOiA0OwoKCQkJcmVuZGVyaW5nUGlwZWxpbmUuU2hhZG93RGlyZWN0aW9uYWxEaXN0YW5jZSA9IGN1cnJlbnRGYXJEaXN0YW5jZVJlbmRlcmluZyA_IDYwMCA6IDIwMDsKCQkJcmVuZGVyaW5nUGlwZWxpbmUuU2hhZG93RGlyZWN0aW9uYWxMaWdodENhc2NhZGVzID0gY3VycmVudEZhckRpc3RhbmNlUmVuZGVyaW5nID8gMyA6IDI7CgoJCQl0cnkKCQkJewoJCQkJVXBkYXRlRm9nQW5kRmFyQ2xpcFBsYW5lKGZvZywgY2FtZXJhKTsKCQkJfQoJCQljYXRjaCAoRXhjZXB0aW9uIGUpCgkJCXsKCQkJCUxvZy5XYXJuaW5nKGUuTWVzc2FnZSk7CgkJCX0KCgkJCW1lc3NhZ2UuSGFuZGxlZCA9IHRydWU7CgkJCXJldHVybjsKCgkJCS8qCgkJCXZhciBzY2VuZSA9IHNlbmRlci5QYXJlbnRSb290IGFzIFNjZW5lOwoJCQlpZiAoc2NlbmUgIT0gbnVsbCkKCQkJewoJCQkJaWYgKHNjZW5lLk9jdHJlZVRocmVhZGluZ01vZGUuVmFsdWUgPT0gT2N0cmVlQ29udGFpbmVyLlRocmVhZGluZ01vZGVFbnVtLkJhY2tncm91bmRUaHJlYWQpCgkJCQkJc2NlbmUuT2N0cmVlVGhyZWFkaW5nTW9kZSA9IE9jdHJlZUNvbnRhaW5lci5UaHJlYWRpbmdNb2RlRW51bS5TaW5nbGVUaHJlYWRlZDsKCQkJCWVsc2UKCQkJCQlzY2VuZS5PY3RyZWVUaHJlYWRpbmdNb2RlID0gT2N0cmVlQ29udGFpbmVyLlRocmVhZGluZ01vZGVFbnVtLkJhY2tncm91bmRUaHJlYWQ7CgkJCX0KCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCQkqLwoJCX0KCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuQykKCQl7CgkJCWN1cnJlbnRSYW5kb21pemVTdHJlZXRMaWdodENvbG9ycyA9ICFjdXJyZW50UmFuZG9taXplU3RyZWV0TGlnaHRDb2xvcnM7CgoJCQlVcGRhdGVMaWdodHNDb2xvcihzZW5kZXIpOwovKgoJCQl2YXIgbGlnaHRzID0gc2VuZGVyLlBhcmVudFJvb3QuR2V0Q29tcG9uZW50KCJTdHJlZXQgbGlnaHQgbGlnaHRzIik7CgkJCWlmKGxpZ2h0cyAhPSBudWxsKQoJCQl7CgkJCQl2YXIgcmFuZG9tID0gbmV3IEZhc3RSYW5kb20oKTsKCQkJCQoJCQkJZm9yZWFjaCh2YXIgbGlnaHQgaW4gbGlnaHRzLkdldENvbXBvbmVudHM8TGlnaHQ+KCkpCgkJCQl7CgkJCQkJaWYoY3VycmVudFJhbmRvbWl6ZVN0cmVldExpZ2h0Q29sb3JzKQoJCQkJCXsKCQkJCQkJdmFyIGNvbG9yID0gbGlnaHQuQ29sb3IuVmFsdWU7CgkJCQkJCXZhciBtYXggPSAwLjZmOwoJCQkJCQljb2xvci5SZWQgKz0gcmFuZG9tLk5leHQoLW1heCwgbWF4KTsKCQkJCQkJY29sb3IuR3JlZW4gKz0gcmFuZG9tLk5leHQoLW1heCwgbWF4KTsKCQkJCQkJY29sb3IuQmx1ZSArPSByYW5kb20uTmV4dCgtbWF4LCBtYXgpOwoJCQkJCQlsaWdodC5Db2xvciA9IGNvbG9yOwoJCQkJCX0KCQkJCQllbHNlCgkJCQkJewoJCQkJCQlsaWdodC5Db2xvciA9IG5ldyBDb2xvclZhbHVlKDEsIDEsIDAuNzExMDE5Nik7CgkJCQkJfQoJCQkJfQoJCQl9CQoqLwoKCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0KCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuTSkKCQl7CgkJCWN1cnJlbnRNaWNyb3BhcnRpY2xlc0luQWlyID0gIWN1cnJlbnRNaWNyb3BhcnRpY2xlc0luQWlyOwoJCQlVcGRhdGVNaWNyb3BhcnRpY2xlc0luQWlyKHNlbmRlcik7CgkJCQoJCQltZXNzYWdlLkhhbmRsZWQgPSB0cnVlOwoJCQlyZXR1cm47CgkJfQoJCS8qaWYgKGtleURvd24uS2V5ID09IEVLZXlzLlApCgkJewoJCQljdXJyZW50UmVmbGVjdGlvblByb2JlID0gIWN1cnJlbnRSZWZsZWN0aW9uUHJvYmU7CgoJCQl2YXIgc2NlbmUgPSBzZW5kZXIuUGFyZW50Um9vdDsKCQkJZm9yZWFjaCAodmFyIHByb2JlIGluIHNjZW5lLkdldENvbXBvbmVudHM8UmVmbGVjdGlvblByb2JlPigpKQoJCQkJcHJvYmUuUmVhbFRpbWUgPSBjdXJyZW50UmVmbGVjdGlvblByb2JlOwoKCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0qLwoJfQp9CgpwdWJsaWMgdm9pZCBHYW1lTW9kZV9JbnB1dE1lc3NhZ2VFdmVudChEcmVhbS5HYW1lTW9kZSBzZW5kZXIsIERyZWFtLklucHV0TWVzc2FnZSBtZXNzYWdlKQp7CglpZiAoIXNlbmRlci5Jc0tleVByZXNzZWQoRUtleXMuQ29udHJvbCkpCgkJUHJvY2Vzc0lucHV0TWVzc2FnZUV2ZW50KHNlbmRlciwgbWVzc2FnZSk7Cn0KCnB1YmxpYyB2b2lkIEdhbWVNb2RlX0VuYWJsZWRJblNpbXVsYXRpb24oRHJlYW0uQ29tcG9uZW50IG9iaikKewoJLy8vL2FjdGl2YXRlIG5pZ2h0IG1vZGUKCS8vUHJvY2Vzc0lucHV0TWVzc2FnZUV2ZW50KChHYW1lTW9kZSlvYmosIG5ldyBJbnB1dE1lc3NhZ2VLZXlEb3duKEVLZXlzLkQ2KSk7CgkKCS8vcmFuZG9taXplIHN0cmVldCBsaWdodHMKCXZhciBsaWdodHMgPSBvYmouUGFyZW50Um9vdC5HZXRDb21wb25lbnQoIlN0cmVldCBsaWdodCBsaWdodHMiKTsKCWlmKGxpZ2h0cyAhPSBudWxsKQoJewoJCXZhciByYW5kb20gPSBuZXcgRmFzdFJhbmRvbSgpOwoJCQoJCWZvcmVhY2godmFyIGxpZ2h0IGluIGxpZ2h0cy5HZXRDb21wb25lbnRzPExpZ2h0PigpKQoJCXsKCQkJLy9yYW5kb21pemUgcm90YXRpb24KCQkJdmFyIHRyID0gbGlnaHQuVHJhbnNmb3JtVjsKCQkJdHIgPSB0ci5VcGRhdGVSb3RhdGlvbihRdWF0ZXJuaW9uLkZyb21Sb3RhdGVCeVoocmFuZG9tLk5leHQoTWF0aC5QSSAqIDIpKSk7CgkJCWxpZ2h0LlRyYW5zZm9ybSA9IHRyOwoJCX0KCgkJVXBkYXRlTGlnaHRzQ29sb3Iob2JqKTsKCX0JCn0=")]
public class DynamicClassC67F2DB374BE1BFF465ED2748CD100FBC63038D3C4FF64C1B40E40302D680F14
{
    public Dream.CSharpScript Owner;
    static bool currentFarDistanceRendering;
    static bool currentNight;
    static int currentWeather;
    static bool currentRandomizeStreetLightColors = true;
    static bool currentMicroparticlesInAir;
    //static bool currentReflectionProbe = true;
    const int Sunny = 0;
    const int RainFalling = 1;
    const int RainFallen = 2;
    void UpdateFogAndFarClipPlane(Fog fog, Camera camera)
    {
        fog.Enabled = currentWeather == RainFalling; //fog.Enabled = !currentNight;// || currentRain;
        fog.Density = currentWeather == RainFalling ? 0.01 : 0.001; //fog.Density = currentRain ? 0.01 : 0.001;
        if (currentWeather == RainFalling) //if (currentRain)
            fog.AffectBackground = 1;
        else
            fog.AffectBackground = currentNight ? 0 : 0.5;
        if (currentNight)
            fog.Color = new ColorValue(0, 0, 0);
        else
            fog.Color = new ColorValue(0.4539608, 0.5160392, 0.6588235);
        if (fog.Enabled && fog.AffectBackground == 1)
            camera.FarClipPlane = 300;
        else
            camera.FarClipPlane = currentFarDistanceRendering ? 2000 : 1000;
    }

    void UpdateMicroparticlesInAir(Component sender)
    {
        var scene = sender.ParentRoot;
        var renderingPipeline = scene.GetComponent<RenderingPipeline_Basic>("Rendering Pipeline");
        var effect = renderingPipeline.GetComponent<RenderingEffect_MicroparticlesInAir>(checkChildren: true);
        if (effect != null)
        {
            if (currentMicroparticlesInAir)
            {
                effect.Color = new ColorValue(1, 0.7, 0.6);
                //effect.Color = new ColorValue(1, 0.8, 0.5);
                effect.Multiplier = 0.0015;
            }
            else
            {
                if (currentNight)
                {
                    effect.Color = new ColorValue(0.75, 0.75, 1);
                    effect.Multiplier = 0.00015;
                }
                else
                {
                    //simulate indirect lighting by means microparticles in air
                    effect.Color = new ColorValue(1, 0.8, 0.628);
                    //effect.Color = new ColorValue(1, 0.8, 0.5);
                    effect.Multiplier = 0.0003;
                }
            //effect.Color = new ColorValue(0.75, 0.75, 1);
            //effect.Multiplier = 0.00015;
            }
        }
    }

    void UpdateLightsColor(Component sender)
    {
        var lights = sender.ParentRoot.GetComponent("Street light lights");
        if (lights != null)
        {
            var random = new FastRandom();
            foreach (var light in lights.GetComponents<Light>())
            {
                if (currentRandomizeStreetLightColors)
                {
                    var color = light.Color.Value;
                    var max = 0.6f;
                    color.Red += random.Next(-max, max);
                    color.Green += random.Next(-max, max);
                    color.Blue += random.Next(-max, max);
                    light.Color = color;
                }
                else
                {
                    light.Color = new ColorValue(1, 1, 0.7110196);
                }
            }
        }
    }

    void ExitFromVehicle(Dream.GameMode gameMode)
    {
        var obj = gameMode.ObjectControlledByPlayer.Value as Vehicle;
        if (obj != null)
        {
            var inputProcessing = obj.GetComponent<VehicleInputProcessing>();
            if (inputProcessing != null)
                inputProcessing.ExitAllObjectsFromVehicle(gameMode);
        }
    }

    void ProcessInputMessageEvent(Dream.GameMode sender, Dream.InputMessage message)
    {
        var keyDown = message as InputMessageKeyDown;
        if (keyDown != null) //&& !sender.IsKeyPressed(EKeys.Control))
        {
            if (keyDown.Key == EKeys.D1)
            {
                var manager = sender.ParentRoot.GetComponent<BuildingManager>();
                if (manager != null)
                {
                    manager.Display = !manager.Display;
                    manager.Collision = manager.Display;
                }

                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D2)
            {
                ExitFromVehicle(sender);
                var system = sender.ParentRoot.GetComponent<TrafficSystem>();
                if (system != null)
                    system.ParkedVehicles = system.ParkedVehicles.Value != 0 ? 0 : 2500; //5000;
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D3)
            {
                ExitFromVehicle(sender);
                var system = sender.ParentRoot.GetComponent<TrafficSystem>();
                if (system != null)
                    system.FlyingVehicles = system.FlyingVehicles.Value != 0 ? 0 : 100; //500;
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D9)
            {
                var system = sender.ParentRoot.GetComponent<TrafficSystem>();
                if (system != null)
                    system.SimulateDynamicObjects = !system.SimulateDynamicObjects;
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D4)
            {
                ExitFromVehicle(sender);
                var system = sender.ParentRoot.GetComponent<TrafficSystem>();
                if (system != null)
                    system.WalkingPedestrians = system.WalkingPedestrians.Value != 0 ? 0 : 100;
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D0)
            {
                var system = sender.ParentRoot.GetComponent<TrafficSystem>();
                if (system != null)
                    system.WalkingPedestriansManageTasks = !system.WalkingPedestriansManageTasks;
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D5)
            {
                var scene = (Scene)sender.ParentRoot;
                var renderingPipeline = scene.GetComponent<RenderingPipeline>("Rendering Pipeline");
                var reflection = renderingPipeline?.GetComponent<RenderingEffect_Reflection>(checkChildren: true);
                var fog = scene.GetComponent("Fog") as Fog;
                var precipitation = renderingPipeline?.GetComponent<RenderingEffect_Precipitation>(checkChildren: true);
                var soundSourceRain = scene.GetComponent("Sound Source Rain") as SoundSource;
                var camera = scene.GetComponent<Camera>("Camera Default");
                var directionalLight = scene.GetComponent("Directional Light") as Light;
                currentWeather++;
                if (currentWeather > 2)
                    currentWeather = 0;
                //currentRain = !currentRain;
                try
                {
                    UpdateFogAndFarClipPlane(fog, camera);
                    soundSourceRain.Enabled = currentWeather == RainFalling;
                    scene.PrecipitationFalling = currentWeather == RainFalling ? 1 : 0;
                    scene.PrecipitationFallen = (currentWeather == RainFalling || currentWeather == RainFallen) ? 1 : 0;
                //precipitation.Enabled = currentRain;
                //soundSourceRain.Enabled = currentRain;
                //scene.PrecipitationFalling = currentRain ? 1 : 0;
                //scene.PrecipitationFallen = currentRain ? 1 : 0;
                /*
								if(currentWeather == RainFalling)//if (currentRain)
								{
									directionalLight.Mask = new ReferenceNoValue(@"Samples\City Demo\Skies\Rain clouds mask\Rain clouds mask.jpg");
									directionalLight.MaskTransform = new Transform(Vector3.Zero, Quaternion.Identity, new Vector3(0.005, 0.005, 0.005));
								}
								else
								{
									directionalLight.Mask = null;
								}
				*/
                }
                catch (Exception e)
                {
                    Log.Warning(e.Message);
                }

                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D6)
            {
                var scene = (Scene)sender.ParentRoot;
                var ambientLight = scene.GetComponent("Ambient Light") as Light;
                var directionalLight = scene.GetComponent("Directional Light") as Light;
                var streetLightLights = scene.GetComponent("Street light lights");
                var sky = scene.GetComponent("Sky") as Sky;
                //var daySky = scene.GetComponent("Day sky");
                //var nightSky = scene.GetComponent("Night sky");
                var fog = scene.GetComponent("Fog") as Fog;
                var camera = scene.GetComponent<Camera>("Camera Default");
                currentNight = !currentNight;
                try
                {
                    scene.TimeOfDay = currentNight ? 0 : 12;
                    ambientLight.Brightness = currentNight ? 15000 : 50000; //25000 : 30000;
                    directionalLight.Enabled = !currentNight;
                    streetLightLights.Enabled = currentNight;
                    sky.ProceduralAtmosphere = currentNight ? 0 : 1;
                    sky.Mode = currentNight ? Sky.ModeEnum.Procedural : Sky.ModeEnum.Resource;
                    //sky.ProceduralStars = currentNight ? 1 : 0;
                    //sky.Mode = currentNight ? Sky.ModeEnum.Resource : Sky.ModeEnum.Procedural;				
                    ////sky.ProceduralIntensity = currentNight ? 0 : 1;
                    ////daySky.Enabled = !currentNight;
                    ////nightSky.Enabled = currentNight;
                    UpdateFogAndFarClipPlane(fog, camera);
                    UpdateMicroparticlesInAir(sender);
                }
                catch (Exception e)
                {
                    Log.Warning(e.Message);
                }

                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D8)
            {
                ExitFromVehicle(sender);
                var system = sender.ParentRoot.GetComponent<TrafficSystem>();
                if (system != null)
                {
                    if (system.ParkedVehiclesObjectMode.Value == TrafficSystem.ObjectModeEnum.VehicleComponent)
                        system.ParkedVehiclesObjectMode = TrafficSystem.ObjectModeEnum.StaticObject;
                    else
                        system.ParkedVehiclesObjectMode = TrafficSystem.ObjectModeEnum.VehicleComponent;
                }

                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.D7)
            {
                currentFarDistanceRendering = !currentFarDistanceRendering;
                var scene = sender.ParentRoot;
                var renderingPipeline = scene.GetComponent<RenderingPipeline_Basic>("Rendering Pipeline");
                var camera = scene.GetComponent<Camera>("Camera Default");
                var fog = scene.GetComponent("Fog") as Fog;
                //camera.FarClipPlane = currentFarDistanceRendering ? 2000 : 1000;
                renderingPipeline.MinimumVisibleSizeOfObjects = currentFarDistanceRendering ? 2 : 4;
                renderingPipeline.ShadowDirectionalDistance = currentFarDistanceRendering ? 600 : 200;
                renderingPipeline.ShadowDirectionalLightCascades = currentFarDistanceRendering ? 3 : 2;
                try
                {
                    UpdateFogAndFarClipPlane(fog, camera);
                }
                catch (Exception e)
                {
                    Log.Warning(e.Message);
                }

                message.Handled = true;
                return;
            /*
			var scene = sender.ParentRoot as Scene;
			if (scene != null)
			{
				if (scene.OctreeThreadingMode.Value == OctreeContainer.ThreadingModeEnum.BackgroundThread)
					scene.OctreeThreadingMode = OctreeContainer.ThreadingModeEnum.SingleThreaded;
				else
					scene.OctreeThreadingMode = OctreeContainer.ThreadingModeEnum.BackgroundThread;
			}
			message.Handled = true;
			return;
			*/
            }

            if (keyDown.Key == EKeys.C)
            {
                currentRandomizeStreetLightColors = !currentRandomizeStreetLightColors;
                UpdateLightsColor(sender);
                /*
			var lights = sender.ParentRoot.GetComponent("Street light lights");
			if(lights != null)
			{
				var random = new FastRandom();
				
				foreach(var light in lights.GetComponents<Light>())
				{
					if(currentRandomizeStreetLightColors)
					{
						var color = light.Color.Value;
						var max = 0.6f;
						color.Red += random.Next(-max, max);
						color.Green += random.Next(-max, max);
						color.Blue += random.Next(-max, max);
						light.Color = color;
					}
					else
					{
						light.Color = new ColorValue(1, 1, 0.7110196);
					}
				}
			}	
*/
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.M)
            {
                currentMicroparticlesInAir = !currentMicroparticlesInAir;
                UpdateMicroparticlesInAir(sender);
                message.Handled = true;
                return;
            }
        /*if (keyDown.Key == EKeys.P)
		{
			currentReflectionProbe = !currentReflectionProbe;

			var scene = sender.ParentRoot;
			foreach (var probe in scene.GetComponents<ReflectionProbe>())
				probe.RealTime = currentReflectionProbe;

			message.Handled = true;
			return;
		}*/
        }
    }

    public void GameMode_InputMessageEvent(Dream.GameMode sender, Dream.InputMessage message)
    {
        if (!sender.IsKeyPressed(EKeys.Control))
            ProcessInputMessageEvent(sender, message);
    }

    public void GameMode_EnabledInSimulation(Dream.Component obj)
    {
        ////activate night mode
        //ProcessInputMessageEvent((GameMode)obj, new InputMessageKeyDown(EKeys.D6));
        //randomize street lights
        var lights = obj.ParentRoot.GetComponent("Street light lights");
        if (lights != null)
        {
            var random = new FastRandom();
            foreach (var light in lights.GetComponents<Light>())
            {
                //randomize rotation
                var tr = light.TransformV;
                tr = tr.UpdateRotation(Quaternion.FromRotateByZ(random.Next(Math.PI * 2)));
                light.Transform = tr;
            }

            UpdateLightsColor(obj);
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgRGVtb01vZGVfU2hvd0tleXNFdmVudChEcmVhbS5EZW1vTW9kZSBzZW5kZXIsIFN5c3RlbS5Db2xsZWN0aW9ucy5HZW5lcmljLkxpc3Q8c3RyaW5nPiBsaW5lcykKewoJdmFyIHN5c3RlbSA9IHNlbmRlci5QYXJlbnRSb290LkdldENvbXBvbmVudDxUcmFmZmljU3lzdGVtPigpOwoJaWYgKHN5c3RlbSA9PSBudWxsKQoJCXJldHVybjsKCXZhciBzY2VuZSA9IHN5c3RlbS5QYXJlbnRSb290IGFzIFNjZW5lOwoJaWYgKHNjZW5lID09IG51bGwpCgkJcmV0dXJuOwoJdmFyIHJlbmRlcmluZ1BpcGVsaW5lID0gc2NlbmUuR2V0Q29tcG9uZW50PFJlbmRlcmluZ1BpcGVsaW5lPigiUmVuZGVyaW5nIFBpcGVsaW5lIik7CglpZiAocmVuZGVyaW5nUGlwZWxpbmUgPT0gbnVsbCkKCQlyZXR1cm47CgoJdmFyIGZhckRpc3RhbmNlUmVuZGVyaW5nID0gcmVuZGVyaW5nUGlwZWxpbmUuTWluaW11bVZpc2libGVTaXplT2ZPYmplY3RzID09IDI7Cgl2YXIgZmFyRGlzdGFuY2VSZW5kZXJpbmdTdHJpbmcgPSBmYXJEaXN0YW5jZVJlbmRlcmluZyA_ICJvbiIgOiAib2ZmIjsKCgl2YXIgcGFya2VkVmVoaWNsZXNBc1N0YXRpYyA9IHN5c3RlbS5QYXJrZWRWZWhpY2xlc09iamVjdE1vZGUuVmFsdWUgPT0gVHJhZmZpY1N5c3RlbS5PYmplY3RNb2RlRW51bS5TdGF0aWNPYmplY3Q7Cgl2YXIgcGFya2VkVmVoaWNsZXNBc1N0YXRpY1N0cmluZyA9IHBhcmtlZFZlaGljbGVzQXNTdGF0aWMgPyAib24iIDogIm9mZiI7CgoJdmFyIG11bHRpdGhyZWFkZWRTY2VuZU9jdHJlZSA9IHNjZW5lLk9jdHJlZVRocmVhZGluZ01vZGUuVmFsdWUgPT0gT2N0cmVlQ29udGFpbmVyLlRocmVhZGluZ01vZGVFbnVtLkJhY2tncm91bmRUaHJlYWQ7Cgl2YXIgbXVsdGl0aHJlYWRlZFNjZW5lT2N0cmVlU3RyaW5nID0gbXVsdGl0aHJlYWRlZFNjZW5lT2N0cmVlID8gIm9uIiA6ICJvZmYiOwoKCXN0cmluZyByYWluU3RhdGU7CglpZiAoc2NlbmUuUHJlY2lwaXRhdGlvbkZhbGxpbmcgPiAwKQoJCXJhaW5TdGF0ZSA9ICJmYWxsaW5nIjsKCWVsc2UgaWYgKHNjZW5lLlByZWNpcGl0YXRpb25GYWxsZW4gPiAwKQoJCXJhaW5TdGF0ZSA9ICJmYWxsZW4iOwoJZWxzZQoJCXJhaW5TdGF0ZSA9ICJzdW5ueSI7CgoJLy92YXIgd2Fsa2luZ1BlZGVzdHJpYW5zTWFuYWdlVGFza3NTdHJpbmcgPSBzeXN0ZW0uV2Fsa2luZ1BlZGVzdHJpYW5zTWFuYWdlVGFza3MuVmFsdWUgPyAib24iIDogIm9mZiI7CgoJbGluZXMuQWRkKCIiKTsKCWxpbmVzLkFkZCgiMSAtIGJ1aWxkaW5ncyIpOwoJbGluZXMuQWRkKCQiMiAtIHBhcmtlZCB2ZWhpY2xlcyAtIHtzeXN0ZW0uR2V0UGFya2VkVmVoaWNsZXMoKS5Db3VudH0iKTsKCWxpbmVzLkFkZCgkIjMgLSBmbHlpbmcgdmVoaWNsZXMgLSB7c3lzdGVtLkdldEZseWluZ09iamVjdHMoKS5Db3VudH0iKTsKCWxpbmVzLkFkZCgkIjQgLSB3YWxraW5nIHBlZGVzdHJpYW5zIC0ge3N5c3RlbS5HZXRXYWxraW5nUGVkZXN0cmlhbnMoKS5Db3VudH0iKTsKCWxpbmVzLkFkZCgkIjUgLSByYWluIC0ge3JhaW5TdGF0ZX0iKTsvLyAtIHt3YWxraW5nUGVkZXN0cmlhbnNNYW5hZ2VUYXNrc1N0cmluZ30iKTsKCWxpbmVzLkFkZCgkIjYgLSB0aW1lIG9mIGRheSIpOy8vIC0ge3dhbGtpbmdQZWRlc3RyaWFuc01hbmFnZVRhc2tzU3RyaW5nfSIpOwoJbGluZXMuQWRkKCQiNyAtIGZhciBkaXN0YW5jZSByZW5kZXJpbmcgLSB7ZmFyRGlzdGFuY2VSZW5kZXJpbmdTdHJpbmd9Iik7CglsaW5lcy5BZGQoJCJDIC0gcmFuZG9taXplIHN0cmVldCBsaWdodCBjb2xvcnMiKTsKCWxpbmVzLkFkZCgkIk0gLSBtaWNyb3BhcnRpY2xlcyBpbiBhaXIgKGR1c3QpIik7CgkvL2xpbmVzLkFkZCgkIlAgLSByZWFsLXRpbWUgcmVmbGVjdGlvbiBwcm9iZSIpOwoJbGluZXMuQWRkKCIiKTsKCWxpbmVzLkFkZCgkIjggLSBwYXJrZWQgdmVoaWNsZXMgYXMgc3RhdGljIG9iamVjdHMgLSB7cGFya2VkVmVoaWNsZXNBc1N0YXRpY1N0cmluZ30iKTsKCWxpbmVzLkFkZCgiOSAtIHNpbXVsYXRlIGZseWluZyB2ZWhpY2xlcyIpOwoJbGluZXMuQWRkKCQiMCAtIGFjdGl2ZSB3YWxraW5nIHBlZGVzdHJpYW5zIik7Ly8gLSB7d2Fsa2luZ1BlZGVzdHJpYW5zTWFuYWdlVGFza3NTdHJpbmd9Iik7CgkvL2xpbmVzLkFkZCgkIjAgLSBtdWx0aXRocmVhZGVkIHNjZW5lIG9jdHJlZSAtIHttdWx0aXRocmVhZGVkU2NlbmVPY3RyZWVTdHJpbmd9Iik7Cn0K")]
public class DynamicClass9AF89C7BA8014154FC5FA18222ADAD7FCBAFBE614D6BC5E7DF49996997D1993B
{
    public Dream.CSharpScript Owner;
    public void DemoMode_ShowKeysEvent(Dream.DemoMode sender, System.Collections.Generic.List<string> lines)
    {
        var system = sender.ParentRoot.GetComponent<TrafficSystem>();
        if (system == null)
            return;
        var scene = system.ParentRoot as Scene;
        if (scene == null)
            return;
        var renderingPipeline = scene.GetComponent<RenderingPipeline>("Rendering Pipeline");
        if (renderingPipeline == null)
            return;
        var farDistanceRendering = renderingPipeline.MinimumVisibleSizeOfObjects == 2;
        var farDistanceRenderingString = farDistanceRendering ? "on" : "off";
        var parkedVehiclesAsStatic = system.ParkedVehiclesObjectMode.Value == TrafficSystem.ObjectModeEnum.StaticObject;
        var parkedVehiclesAsStaticString = parkedVehiclesAsStatic ? "on" : "off";
        var multithreadedSceneOctree = scene.OctreeThreadingMode.Value == OctreeContainer.ThreadingModeEnum.BackgroundThread;
        var multithreadedSceneOctreeString = multithreadedSceneOctree ? "on" : "off";
        string rainState;
        if (scene.PrecipitationFalling > 0)
            rainState = "falling";
        else if (scene.PrecipitationFallen > 0)
            rainState = "fallen";
        else
            rainState = "sunny";
        //var walkingPedestriansManageTasksString = system.WalkingPedestriansManageTasks.Value ? "on" : "off";
        lines.Add("");
        lines.Add("1 - buildings");
        lines.Add($"2 - parked vehicles - {system.GetParkedVehicles().Count}");
        lines.Add($"3 - flying vehicles - {system.GetFlyingObjects().Count}");
        lines.Add($"4 - walking pedestrians - {system.GetWalkingPedestrians().Count}");
        lines.Add($"5 - rain - {rainState}"); // - {walkingPedestriansManageTasksString}");
        lines.Add($"6 - time of day"); // - {walkingPedestriansManageTasksString}");
        lines.Add($"7 - far distance rendering - {farDistanceRenderingString}");
        lines.Add($"C - randomize street light colors");
        lines.Add($"M - microparticles in air (dust)");
        //lines.Add($"P - real-time reflection probe");
        lines.Add("");
        lines.Add($"8 - parked vehicles as static objects - {parkedVehiclesAsStaticString}");
        lines.Add("9 - simulate flying vehicles");
        lines.Add($"0 - active walking pedestrians"); // - {walkingPedestriansManageTasksString}");
    //lines.Add($"0 - multithreaded scene octree - {multithreadedSceneOctreeString}");
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uX0NsaWNrKERyZWFtLkJ1dHRvbjNEIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvcikKewoJdmFyIHNjZW5lID0gc2VuZGVyLlBhcmVudFNjZW5lOwoKCXZhciBncm91bmQgPSBzY2VuZS5HZXRDb21wb25lbnQoIkdyb3VuZCIpIGFzIE1lc2hJblNwYWNlOwoJaWYgKGdyb3VuZCAhPSBudWxsKQoJewoJCWlmICghZ3JvdW5kLlJlcGxhY2VNYXRlcmlhbC5SZWZlcmVuY2VTcGVjaWZpZWQpCgkJewoJCQlncm91bmQuUmVwbGFjZU1hdGVyaWFsID0gUmVmZXJlbmNlVXRpbGl0eS5NYWtlUmVmZXJlbmNlKAoJCQkJQCJDb250ZW50XE1hdGVyaWFsc1xCYXNpYyBMaWJyYXJ5XENvbmNyZXRlXENvbmNyZXRlIEZsb29yIDAxLm1hdGVyaWFsIik7CgkJfQoJCWVsc2UKCQkJZ3JvdW5kLlJlcGxhY2VNYXRlcmlhbCA9IG51bGw7Cgl9Cn0K")]
public class DynamicClass8DFF5C73D2F84191E06AE22727D901550305F23400C5DBCF823E6F9100B60C8E
{
    public Dream.CSharpScript Owner;
    public void Button_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        var scene = sender.ParentScene;
        var ground = scene.GetComponent("Ground") as MeshInSpace;
        if (ground != null)
        {
            if (!ground.ReplaceMaterial.ReferenceSpecified)
            {
                ground.ReplaceMaterial = ReferenceUtility.MakeReference(@"Content\Materials\Basic Library\Concrete\Concrete Floor 01.material");
            }
            else
                ground.ReplaceMaterial = null;
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgUmVndWxhdG9yX1ZhbHVlQ2hhbmdlZChEcmVhbS5SZWd1bGF0b3Igb2JqKQp7Cgl2YXIgc2NlbmUgPSBvYmouUGFyZW50U2NlbmU7CgoJdmFyIGdyb3VuZCA9IHNjZW5lLkdldENvbXBvbmVudCgiR3JvdW5kIikgYXMgTWVzaEluU3BhY2U7CglpZiAoZ3JvdW5kICE9IG51bGwpCgkJZ3JvdW5kLkNvbG9yID0gQ29sb3JWYWx1ZS5MZXJwKG5ldyBDb2xvclZhbHVlKDEsIDEsIDEpLCBuZXcgQ29sb3JWYWx1ZSgwLjQsIDAuOSwgMC40KSwgKGZsb2F0KW9iai5WYWx1ZSk7Cn0K")]
public class DynamicClass6139DBC0F0D7D3E3A62FADAFB20A90CA69709F5F51E8B82FAD2129F0E565CD3B
{
    public Dream.CSharpScript Owner;
    public void Regulator_ValueChanged(Dream.Regulator obj)
    {
        var scene = obj.ParentScene;
        var ground = scene.GetComponent("Ground") as MeshInSpace;
        if (ground != null)
            ground.Color = ColorValue.Lerp(new ColorValue(1, 1, 1), new ColorValue(0.4, 0.9, 0.4), (float)obj.Value);
    }
}

[CSharpScriptGeneratedAttribute("UmVuZGVyaW5nUGlwZWxpbmUgR2V0UGlwZWxpbmUoKQp7CglzdHJpbmcgbmFtZTsKCWlmKEVuZ2luZUFwcC5FbmdpbmVUaW1lICUgNiA+IDMpCgkJbmFtZSA9ICJSZW5kZXJpbmcgUGlwZWxpbmUiOwoJZWxzZQoJCW5hbWUgPSAiUmVuZGVyaW5nIFBpcGVsaW5lIDIiOwoJCQoJcmV0dXJuIE93bmVyLlBhcmVudC5HZXRDb21wb25lbnQobmFtZSkgYXMgUmVuZGVyaW5nUGlwZWxpbmU7Cn0K")]
public class DynamicClassE9187D41516A838882B97D8B60F698D11F337B7737278CBFF9DB427D2BB97E84
{
    public Dream.CSharpScript Owner;
    RenderingPipeline GetPipeline()
    {
        string name;
        if (EngineApp.EngineTime % 6 > 3)
            name = "Rendering Pipeline";
        else
            name = "Rendering Pipeline 2";
        return Owner.Parent.GetComponent(name) as RenderingPipeline;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uX0NsaWNrKERyZWFtLkJ1dHRvbjNEIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvcikKewoJdmFyIHNjZW5lID0gc2VuZGVyLlBhcmVudFNjZW5lOwoKCXZhciBncm91bmQgPSBzY2VuZS5HZXRDb21wb25lbnQoIkdyb3VuZCIpIGFzIE1lc2hJblNwYWNlOwoJaWYgKGdyb3VuZCAhPSBudWxsKQoJewoJCWlmICghZ3JvdW5kLlJlcGxhY2VNYXRlcmlhbC5SZWZlcmVuY2VTcGVjaWZpZWQpCgkJewoJCQlncm91bmQuUmVwbGFjZU1hdGVyaWFsID0gUmVmZXJlbmNlVXRpbGl0eS5NYWtlUmVmZXJlbmNlKCBAIkJhc2VcTWF0ZXJpYWxzXERhcmsgWWVsbG93Lm1hdGVyaWFsIik7CgkJfQoJCWVsc2UKCQkJZ3JvdW5kLlJlcGxhY2VNYXRlcmlhbCA9IG51bGw7Cgl9Cn0K")]
public class DynamicClass7F78427C4C6AF7DC1F558A057B282761439E1862D6416BCA99334673771FF763
{
    public Dream.CSharpScript Owner;
    public void Button_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        var scene = sender.ParentScene;
        var ground = scene.GetComponent("Ground") as MeshInSpace;
        if (ground != null)
        {
            if (!ground.ReplaceMaterial.ReferenceSpecified)
            {
                ground.ReplaceMaterial = ReferenceUtility.MakeReference(@"Base\Materials\Dark Yellow.material");
            }
            else
                ground.ReplaceMaterial = null;
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQ2hhcmFjdGVyX1VwZGF0ZUV2ZW50KERyZWFtLkNvbXBvbmVudCBzZW5kZXIsIGZsb2F0IGRlbHRhKQp7Cgl2YXIgY2hhcmFjdGVyID0gc2VuZGVyIGFzIENoYXJhY3RlcjsKCWlmKGNoYXJhY3RlciAhPSBudWxsKQoJewoJCS8vZmluZ2VycwoKCQl7CgkJCXZhciB2YWx1ZSA9IChNYXRoLlNpbihUaW1lLkN1cnJlbnQgKiAxLjUpICsgMSkgLyAyOwoJCQkKCQkJLy9jaGFyYWN0ZXIuTGVmdEhhbmRUaHVtYkZpbmdlckZsZXhpb25GYWN0b3IgPSAxOwoJCQkvL2NoYXJhY3Rlci5MZWZ0SGFuZFRodW1iRmluZ2VyRmxleGlvblZhbHVlID0gdmFsdWU7CgkJCWNoYXJhY3Rlci5MZWZ0SGFuZEluZGV4RmluZ2VyRmxleGlvbkZhY3RvciA9IDE7CgkJCWNoYXJhY3Rlci5MZWZ0SGFuZEluZGV4RmluZ2VyRmxleGlvblZhbHVlID0gdmFsdWU7CgkJCWNoYXJhY3Rlci5MZWZ0SGFuZE1pZGRsZUZpbmdlckZsZXhpb25GYWN0b3IgPSAxOwoJCQljaGFyYWN0ZXIuTGVmdEhhbmRNaWRkbGVGaW5nZXJGbGV4aW9uVmFsdWUgPSB2YWx1ZTsKCQkJY2hhcmFjdGVyLkxlZnRIYW5kUmluZ0ZpbmdlckZsZXhpb25GYWN0b3IgPSAxOwoJCQljaGFyYWN0ZXIuTGVmdEhhbmRSaW5nRmluZ2VyRmxleGlvblZhbHVlID0gdmFsdWU7CgkJCWNoYXJhY3Rlci5MZWZ0SGFuZExpdHRsZUZpbmdlckZsZXhpb25GYWN0b3IgPSAxOwoJCQljaGFyYWN0ZXIuTGVmdEhhbmRMaXR0bGVGaW5nZXJGbGV4aW9uVmFsdWUgPSB2YWx1ZTsKCQl9CgoJCXsKCQkJdmFyIHZhbHVlID0gKE1hdGguU2luKChUaW1lLkN1cnJlbnQgKyAxKSAqIDEuNSkgKyAxKSAvIDI7CgoJCQkvL2NoYXJhY3Rlci5SaWdodEhhbmRUaHVtYkZpbmdlckZsZXhpb25GYWN0b3IgPSAxOwoJCQkvL2NoYXJhY3Rlci5SaWdodEhhbmRUaHVtYkZpbmdlckZsZXhpb25WYWx1ZSA9IHZhbHVlOwoJCQljaGFyYWN0ZXIuUmlnaHRIYW5kSW5kZXhGaW5nZXJGbGV4aW9uRmFjdG9yID0gMTsKCQkJY2hhcmFjdGVyLlJpZ2h0SGFuZEluZGV4RmluZ2VyRmxleGlvblZhbHVlID0gdmFsdWU7CgkJCWNoYXJhY3Rlci5SaWdodEhhbmRNaWRkbGVGaW5nZXJGbGV4aW9uRmFjdG9yID0gMTsKCQkJY2hhcmFjdGVyLlJpZ2h0SGFuZE1pZGRsZUZpbmdlckZsZXhpb25WYWx1ZSA9IHZhbHVlOwoJCQljaGFyYWN0ZXIuUmlnaHRIYW5kUmluZ0ZpbmdlckZsZXhpb25GYWN0b3IgPSAxOwoJCQljaGFyYWN0ZXIuUmlnaHRIYW5kUmluZ0ZpbmdlckZsZXhpb25WYWx1ZSA9IHZhbHVlOwoJCQljaGFyYWN0ZXIuUmlnaHRIYW5kTGl0dGxlRmluZ2VyRmxleGlvbkZhY3RvciA9IDE7CgkJCWNoYXJhY3Rlci5SaWdodEhhbmRMaXR0bGVGaW5nZXJGbGV4aW9uVmFsdWUgPSB2YWx1ZTsKCQl9Cgl9Cn0K")]
public class DynamicClassCDB5D83A5E521D2C3F2AEE939EFDB5DB4BDCD1C00C80E58CED55D5A281AEA95E
{
    public Dream.CSharpScript Owner;
    public void Character_UpdateEvent(Dream.Component sender, float delta)
    {
        var character = sender as Character;
        if (character != null)
        {
            //fingers
            {
                var value = (Math.Sin(Time.Current * 1.5) + 1) / 2;
                //character.LeftHandThumbFingerFlexionFactor = 1;
                //character.LeftHandThumbFingerFlexionValue = value;
                character.LeftHandIndexFingerFlexionFactor = 1;
                character.LeftHandIndexFingerFlexionValue = value;
                character.LeftHandMiddleFingerFlexionFactor = 1;
                character.LeftHandMiddleFingerFlexionValue = value;
                character.LeftHandRingFingerFlexionFactor = 1;
                character.LeftHandRingFingerFlexionValue = value;
                character.LeftHandLittleFingerFlexionFactor = 1;
                character.LeftHandLittleFingerFlexionValue = value;
            }

            {
                var value = (Math.Sin((Time.Current + 1) * 1.5) + 1) / 2;
                //character.RightHandThumbFingerFlexionFactor = 1;
                //character.RightHandThumbFingerFlexionValue = value;
                character.RightHandIndexFingerFlexionFactor = 1;
                character.RightHandIndexFingerFlexionValue = value;
                character.RightHandMiddleFingerFlexionFactor = 1;
                character.RightHandMiddleFingerFlexionValue = value;
                character.RightHandRingFingerFlexionFactor = 1;
                character.RightHandRingFingerFlexionValue = value;
                character.RightHandLittleFingerFlexionFactor = 1;
                character.RightHandLittleFingerFlexionValue = value;
            }
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQ2hhcmFjdGVyQUlfT2JqZWN0SW50ZXJhY3Rpb25JbnB1dE1lc3NhZ2VFdmVudChEcmVhbS5BSSBzZW5kZXIsIERyZWFtLkdhbWVNb2RlIGdhbWVNb2RlLCBDb21wb25lbnQgaW5pdGlhdG9yLCBEcmVhbS5JbnB1dE1lc3NhZ2UgbWVzc2FnZSwgcmVmIGJvb2wgaGFuZGxlZCkKewoJLy92YXIga2V5RG93biA9IG1lc3NhZ2UgYXMgSW5wdXRNZXNzYWdlS2V5RG93bjsKCS8vaWYgKGtleURvd24gIT0gbnVsbCAmJiAoa2V5RG93bi5LZXkgPT0gZ2FtZU1vZGUuS2V5SW50ZXJhY3QxIHx8IGtleURvd24uS2V5ID09IGdhbWVNb2RlLktleUludGVyYWN0MikpCgl2YXIgYnV0dG9uRG93biA9IG1lc3NhZ2UgYXMgSW5wdXRNZXNzYWdlTW91c2VCdXR0b25Eb3duOwoJaWYgKGJ1dHRvbkRvd24gIT0gbnVsbCkKCXsKCQkvL25vIG5ldHdvcmsgc3VwcG9ydC4gZm9yIG5ldHdvcmtpbmcgc3VwcG9ydCBpcyBlYXNpZXIgdG8gdXNlIEZsb3cgR3JhcGggYmFzZWQgdmFyaWFudAoKCQkvL2NyZWF0ZSBpbnRlcmFjdGlvbgoJCXZhciBpbnRlcmFjdGlvbiA9IGdhbWVNb2RlLkNyZWF0ZUNvbXBvbmVudDxDb250aW51b3VzSW50ZXJhY3Rpb24+KGVuYWJsZWQ6IGZhbHNlKTsKCQlpbnRlcmFjdGlvbi5DcmVhdG9yID0gc2VuZGVyOwoJCWludGVyYWN0aW9uLlNlY29uZFBhcnRpY2lwYW50ID0gZ2FtZU1vZGUuT2JqZWN0Q29udHJvbGxlZEJ5UGxheWVyLlZhbHVlOwoJCQoJCS8vc2V0IHVwIHRoZSBmaXJzdCBtZXNzYWdlIGZyb20gTlBDIGFuZCBwb3NzaWJsZSBhbnN3ZXJzCgkJdmFyIGJsb2NrID0gbmV3IFRleHRCbG9jaygpOwoJCWJsb2NrLlNldEF0dHJpYnV0ZSgiTWVzc2FnZUlEIiwgIjEiKTsKCQlibG9jay5TZXRBdHRyaWJ1dGUoIk1lc3NhZ2UiLCAiSGkhIEhvdyBjYW4gSSBoZWxwIHlvdT8iKTsKCQlibG9jay5TZXRBdHRyaWJ1dGUoIkFuc3dlciAxIiwgIlNheSBzb21ldGhpbmcgZWxzZSIpOwoJCWJsb2NrLlNldEF0dHJpYnV0ZSgiQW5zd2VyIDIiLCAiQnllIik7CgkJaW50ZXJhY3Rpb24uQ3VycmVudE1lc3NhZ2VGcm9tQ3JlYXRvciA9IGJsb2NrLkR1bXBUb1N0cmluZygpOwoKCQlpbnRlcmFjdGlvbi5NZXNzYWdlRnJvbVBhcnRpY2lwYW50RXZlbnQgKz0gZGVsZWdhdGUgKENvbnRpbnVvdXNJbnRlcmFjdGlvbiBzZW5kZXIyLCBzdHJpbmcgbWVzc2FnZTIpCgkJewoJCQkvL3Byb2Nlc3MgbWVzc2FnZXMgZnJvbSBOUEMKCQkJCgkJCXZhciBibG9jazIgPSBUZXh0QmxvY2suUGFyc2UobWVzc2FnZTIsIG91dCBfKTsKCQkJaWYgKGJsb2NrMiAhPSBudWxsKQoJCQl7CgkJCQl2YXIgbWVzc2FnZUlEID0gYmxvY2syLkdldEF0dHJpYnV0ZSgiTWVzc2FnZUlEIik7CgkJCQl2YXIgYW5zd2VyID0gYmxvY2syLkdldEF0dHJpYnV0ZSgiQW5zd2VyIik7CgkJCQkvL0xvZy5JbmZvKGFuc3dlcik7CgkJCQkKCQkJCS8vZ2VuZXJhdGUgYW5zd2VycyB0byBtZXNzYWdlIDEgCgkJCQlpZihtZXNzYWdlSUQgPT0gIjEiKQoJCQkJewoJCQkJCWlmIChhbnN3ZXIgPT0gIjEiKQoJCQkJCXsKCQkJCQkJdmFyIGJsb2NrMyA9IG5ldyBUZXh0QmxvY2soKTsKCQkJCQkJYmxvY2szLlNldEF0dHJpYnV0ZSgiTWVzc2FnZUlEIiwgIjIiKTsKCQkJCQkJYmxvY2szLlNldEF0dHJpYnV0ZSgiTWVzc2FnZSIsICJObyBwcm9ibGVtIDopIik7CgkJCQkJCWJsb2NrMy5TZXRBdHRyaWJ1dGUoIkFuc3dlciAxIiwgIkJ5ZSIpOwoJCQkJCQlpbnRlcmFjdGlvbi5DdXJyZW50TWVzc2FnZUZyb21DcmVhdG9yID0gYmxvY2szLkR1bXBUb1N0cmluZygpOwoJCQkJCX0KCQkJCQlpZiAoYW5zd2VyID09ICIyIikKCQkJCQl7CgkJCQkJCXNlbmRlcjIuUmVtb3ZlRnJvbVBhcmVudCh0cnVlKTsKCQkJCQl9CgkJCQl9CgoJCQkJLy9nZW5lcmF0ZSBhbnN3ZXJzIHRvIG1lc3NhZ2UgMiAKCQkJCWlmKG1lc3NhZ2VJRCA9PSAiMiIpCgkJCQl7CgkJCQkJaWYgKGFuc3dlciA9PSAiMSIpCgkJCQkJewoJCQkJCQlzZW5kZXIyLlJlbW92ZUZyb21QYXJlbnQodHJ1ZSk7CgkJCQkJfQoJCQkJfQoJCQl9CgkJfTsKCgkJaW50ZXJhY3Rpb24uRW5hYmxlZCA9IHRydWU7CgoJCWhhbmRsZWQgPSB0cnVlOwoJfQp9Cg==")]
public class DynamicClass379DD6400F019605316AC72E844E89779BC3E7FB4BBF0411E3F819BB08869F4C
{
    public Dream.CSharpScript Owner;
    public void CharacterAI_ObjectInteractionInputMessageEvent(Dream.AI sender, Dream.GameMode gameMode, Component initiator, Dream.InputMessage message, ref bool handled)
    {
        //var keyDown = message as InputMessageKeyDown;
        //if (keyDown != null && (keyDown.Key == gameMode.KeyInteract1 || keyDown.Key == gameMode.KeyInteract2))
        var buttonDown = message as InputMessageMouseButtonDown;
        if (buttonDown != null)
        {
            //no network support. for networking support is easier to use Flow Graph based variant
            //create interaction
            var interaction = gameMode.CreateComponent<ContinuousInteraction>(enabled: false);
            interaction.Creator = sender;
            interaction.SecondParticipant = gameMode.ObjectControlledByPlayer.Value;
            //set up the first message from NPC and possible answers
            var block = new TextBlock();
            block.SetAttribute("MessageID", "1");
            block.SetAttribute("Message", "Hi! How can I help you?");
            block.SetAttribute("Answer 1", "Say something else");
            block.SetAttribute("Answer 2", "Bye");
            interaction.CurrentMessageFromCreator = block.DumpToString();
            interaction.MessageFromParticipantEvent += delegate (ContinuousInteraction sender2, string message2)
            {
                //process messages from NPC
                var block2 = TextBlock.Parse(message2, out _);
                if (block2 != null)
                {
                    var messageID = block2.GetAttribute("MessageID");
                    var answer = block2.GetAttribute("Answer");
                    //Log.Info(answer);
                    //generate answers to message 1 
                    if (messageID == "1")
                    {
                        if (answer == "1")
                        {
                            var block3 = new TextBlock();
                            block3.SetAttribute("MessageID", "2");
                            block3.SetAttribute("Message", "No problem :)");
                            block3.SetAttribute("Answer 1", "Bye");
                            interaction.CurrentMessageFromCreator = block3.DumpToString();
                        }

                        if (answer == "2")
                        {
                            sender2.RemoveFromParent(true);
                        }
                    }

                    //generate answers to message 2 
                    if (messageID == "2")
                    {
                        if (answer == "1")
                        {
                            sender2.RemoveFromParent(true);
                        }
                    }
                }
            }

            ;
            interaction.Enabled = true;
            handled = true;
        }
    }
}

[CSharpScriptGeneratedAttribute("Ym9vbCBNZXRob2QoKQp7CgkvL3ByZXZlbnQgZXhlY3V0aW9uIHRoZSBzY3JpcHQgaW4gdGhlIGVkaXRvciBhbmQgd2hlbiBsb2FkaW5nCglpZihFbmdpbmVBcHAuSXNTaW11bGF0aW9uICYmICFPd25lci5QYXJlbnRSb290LkhpZXJhcmNoeUNvbnRyb2xsZXIuTG9hZGluZykKCXsKCQkvL2dldCBjdXJyZW50IGludGVyYWN0aW9uCgkJdmFyIGludGVyYWN0aW9uID0gQ29udGludW91c0ludGVyYWN0aW9uLkxhdGVzdDsKCgkJLy9nZXQgYSBjaGFyYWN0ZXIgb2YgdGhlIHBsYXllcgoJCXZhciBwbGF5ZXJDaGFyYWN0ZXIgPSAoQ2hhcmFjdGVyKWludGVyYWN0aW9uLlNlY29uZFBhcnRpY2lwYW50LlZhbHVlOwoKCQkvL2NoZWNrcyBwbGF5ZXIncyBjaGFyYWN0ZXIgaGFzIGEga2V5CgkJdmFyIGl0ZW0gPSBwbGF5ZXJDaGFyYWN0ZXIuR2V0SXRlbUJ5UmVzb3VyY2VOYW1lKEAiQ29udGVudFxJdGVtcyAzRFxEcmVhbVxLZXlcS2V5Lml0ZW10eXBlIik7CgkJaWYgKGl0ZW0gIT0gbnVsbCkKCQkJcmV0dXJuIHRydWU7Cgl9CgkKCXJldHVybiBmYWxzZTsKfQo=")]
public class DynamicClass155C4C3621F0F616913FDA047B9C359672FD458752867271E31D5BD05E347BB1
{
    public Dream.CSharpScript Owner;
    bool Method()
    {
        //prevent execution the script in the editor and when loading
        if (EngineApp.IsSimulation && !Owner.ParentRoot.HierarchyController.Loading)
        {
            //get current interaction
            var interaction = ContinuousInteraction.Latest;
            //get a character of the player
            var playerCharacter = (Character)interaction.SecondParticipant.Value;
            //checks player's character has a key
            var item = playerCharacter.GetItemByResourceName(@"Content\Items 3D\Dream\Key\Key.itemtype");
            if (item != null)
                return true;
        }

        return false;
    }
}

[CSharpScriptGeneratedAttribute("dm9pZCBNZXRob2QoKQp7CglMb2cuSW5mbygiTWVzc2FnZSBmcm9tIHRoZSBkaWFsb2d1ZSIpOwp9Cg==")]
public class DynamicClassCD77F714BBDC128E3675B41DB2C321D17906634F20B508D44777046026BCAD4D
{
    public Dream.CSharpScript Owner;
    void Method()
    {
        Log.Info("Message from the dialogue");
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgSW5kaXJlY3RMaWdodGluZ19VcGRhdGVFdmVudChEcmVhbS5Db21wb25lbnQgc2VuZGVyLCBmbG9hdCBkZWx0YSkKewoJdmFyIGVmZmVjdCA9IHNlbmRlciBhcyBSZW5kZXJpbmdFZmZlY3RfSW5kaXJlY3RMaWdodGluZzsKCWlmKGVmZmVjdCAhPSBudWxsKQoJCWVmZmVjdC5JbnRlbnNpdHkgPSAoVGltZS5DdXJyZW50ICUgOC4wKSA+IDQgPyAxIDogMDsKfQo=")]
public class DynamicClass47DD96EFAAEE4EAA76FFE5B1B3AEEB79FDBF0DD0F3C3EB14A7AA783B1DB1DD7E
{
    public Dream.CSharpScript Owner;
    public void IndirectLighting_UpdateEvent(Dream.Component sender, float delta)
    {
        var effect = sender as RenderingEffect_IndirectLighting;
        if (effect != null)
            effect.Intensity = (Time.Current % 8.0) > 4 ? 1 : 0;
    }
}

[CSharpScriptGeneratedAttribute("VHJhbnNmb3JtIE1ldGhvZCgpCnsKCXZhciBhbmdsZSA9IEVuZ2luZUFwcC5FbmdpbmVUaW1lICogMC4zOwoJdmFyIG9mZnNldCA9IG5ldyBWZWN0b3IzKE1hdGguQ29zKGFuZ2xlKSwgTWF0aC5TaW4oYW5nbGUpLCAwKSAqIDIuNTsKCXZhciBsb29rVG8gPSBuZXcgVmVjdG9yMygxMS43Mzc0ODM5MTI0ODI3LCAtMC4wNTE3NzY3NTAzMjQzOSwgLTE1LjUwOTI3NTU4MjUwOTIpOwoJdmFyIGxvb2tBdCA9IFF1YXRlcm5pb24uTG9va0F0KC1vZmZzZXQsIG5ldyBWZWN0b3IzKDAsMCwxKSk7CgkKCXJldHVybiBuZXcgVHJhbnNmb3JtKCBsb29rVG8gKyBvZmZzZXQsIGxvb2tBdCwgVmVjdG9yMy5PbmUgKTsKfQo=")]
public class DynamicClass38E1E68F4590ADDA8A2E2D87A752F325B659F81F3159DB8B10100F7BB9E01C46
{
    public Dream.CSharpScript Owner;
    Transform Method()
    {
        var angle = EngineApp.EngineTime * 0.3;
        var offset = new Vector3(Math.Cos(angle), Math.Sin(angle), 0) * 2.5;
        var lookTo = new Vector3(11.7374839124827, -0.05177675032439, -15.5092755825092);
        var lookAt = Quaternion.LookAt(-offset, new Vector3(0, 0, 1));
        return new Transform(lookTo + offset, lookAt, Vector3.One);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQnV0dG9uX0NsaWNrKERyZWFtLkJ1dHRvbjNEIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvcikKewoJdmFyIHNjZW5lID0gc2VuZGVyLlBhcmVudFNjZW5lOwoKCS8vb3BlbiBvciBjbG9zZSB0aGUgZ2F0ZQoJdmFyIGdhdGUgPSBzY2VuZS5HZXRDb21wb25lbnQ8R2F0ZT4oIkRlZmF1bHQgR2F0ZSAyIik7CglpZihnYXRlICE9IG51bGwpCgl7CgkJZ2F0ZS5UcnlTd2l0Y2goaW5pdGlhdG9yKTsKCgkJLy8hISEhYWRkIG5ldHdvcmtpbmcgc3VwcG9ydAoJCS8vZ2F0ZS5UcnlTZXRTdGF0ZQoJCS8vZ2F0ZS5EZXNpcmVkU3RhdGUgPSBzZW5kZXIuQWN0aXZhdGVkLlZhbHVlID8gMSA6IDA7Cgl9CQp9Cg==")]
public class DynamicClassD4A69AFCDFB898EAB64B152AF74F852AC4DE1BD01E25194C5CCFE78953748E49
{
    public Dream.CSharpScript Owner;
    public void Button_Click(Dream.Button3D sender, Dream.Component initiator)
    {
        var scene = sender.ParentScene;
        //open or close the gate
        var gate = scene.GetComponent<Gate>("Default Gate 2");
        if (gate != null)
        {
            gate.TrySwitch(initiator);
        //!!!!add networking support
        //gate.TrySetState
        //gate.DesiredState = sender.Activated.Value ? 1 : 0;
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgSW50ZXJhY3RpdmVPYmplY3RfQ2xpY2soRHJlYW0uSW50ZXJhY3RpdmVPYmplY3Qgc2VuZGVyLCBEcmVhbS5Db21wb25lbnQgaW5pdGlhdG9yKQp7CgkvL3Nob3cgc2NyZWVuIG1lc3NhZ2UKCXZhciB0ZXh0ID0gIkNsaWNrISI7CglpZiAoc2VuZGVyLk5ldHdvcmtJc1NlcnZlcikKCXsKCQl2YXIgZ2FtZUxvZ2ljID0gR2FtZUxvZ2ljLkdldEZyb21Db21wb25lbnQoaW5pdGlhdG9yKTsKCQlnYW1lTG9naWM_LlNlcnZlcl9TZW5kU2NyZWVuTWVzc2FnZVRvQ2xpZW50QnlDb250cm9sbGVkT2JqZWN0KGluaXRpYXRvciwgdGV4dCwgZmFsc2UpOwoJfQoJZWxzZQoJCVNjcmVlbk1lc3NhZ2VzLkFkZCh0ZXh0KTsKfQo=")]
public class DynamicClass2540BBE8E7C4B0386D824509A1914824CA8ED7890A71E1DAB84641200E6D78C7
{
    public Dream.CSharpScript Owner;
    public void InteractiveObject_Click(Dream.InteractiveObject sender, Dream.Component initiator)
    {
        //show screen message
        var text = "Click!";
        if (sender.NetworkIsServer)
        {
            var gameLogic = GameLogic.GetFromComponent(initiator);
            gameLogic?.Server_SendScreenMessageToClientByControlledObject(initiator, text, false);
        }
        else
            ScreenMessages.Add(text);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgRGVmYXVsdEdhdGUzX0NhblN3aXRjaChEcmVhbS5HYXRlIHNlbmRlciwgRHJlYW0uQ29tcG9uZW50IGluaXRpYXRvciwgcmVmIGJvb2wgY2FuU3dpdGNoKQp7CgkvL2dldCBhIGNoYXJhY3RlciBvZiB0aGUgcGxheWVyCgl2YXIgcGxheWVyQ2hhcmFjdGVyID0gaW5pdGlhdG9yIGFzIENoYXJhY3RlcjsKCWlmIChwbGF5ZXJDaGFyYWN0ZXIgIT0gbnVsbCkKCXsKCQkvL2NoZWNrcyBwbGF5ZXIncyBjaGFyYWN0ZXIgaGFzIGEga2V5CgkJdmFyIGl0ZW0gPSBwbGF5ZXJDaGFyYWN0ZXIuR2V0SXRlbUJ5UmVzb3VyY2VOYW1lKEAiQ29udGVudFxJdGVtcyAzRFxEcmVhbVxLZXlcS2V5Lml0ZW10eXBlIik7CgkJaWYgKGl0ZW0gPT0gbnVsbCkKCQl7CgkJCS8vc2hvdyBzY3JlZW4gbWVzc2FnZQoJCQl2YXIgdGV4dCA9ICJZb3UgbmVlZCB0byBoYXZlIGEga2V5IHRvIG9wZW4gdGhlIGRvb3IuIjsJCQkKCQkJaWYoc2VuZGVyLk5ldHdvcmtJc1NlcnZlcikgLy9pZihTaW11bGF0aW9uQXBwU2VydmVyLlNlcnZlciAhPSBudWxsKQoJCQl7CgkJCQl2YXIgZ2FtZUxvZ2ljID0gR2FtZUxvZ2ljLkdldEZyb21Db21wb25lbnQoaW5pdGlhdG9yKTsKCQkJCWdhbWVMb2dpYz8uU2VydmVyX1NlbmRTY3JlZW5NZXNzYWdlVG9DbGllbnRCeUNvbnRyb2xsZWRPYmplY3QoaW5pdGlhdG9yLCB0ZXh0LCBmYWxzZSk7CgkJCX0KCQkJZWxzZQoJCQkJU2NyZWVuTWVzc2FnZXMuQWRkKHRleHQpOwoJCQkJCgkJCS8vc2V0IGNhbid0IGludGVyYWN0IAoJCQljYW5Td2l0Y2ggPSBmYWxzZTsKCQkJCgkJCXJldHVybjsKCQl9Cgl9CQkJCn0K")]
public class DynamicClass081C487F7C5E14EBAEB54D7D57838A5A88892383AA82AC0E65F59E325C62384B
{
    public Dream.CSharpScript Owner;
    public void DefaultGate3_CanSwitch(Dream.Gate sender, Dream.Component initiator, ref bool canSwitch)
    {
        //get a character of the player
        var playerCharacter = initiator as Character;
        if (playerCharacter != null)
        {
            //checks player's character has a key
            var item = playerCharacter.GetItemByResourceName(@"Content\Items 3D\Dream\Key\Key.itemtype");
            if (item == null)
            {
                //show screen message
                var text = "You need to have a key to open the door.";
                if (sender.NetworkIsServer) //if(SimulationAppServer.Server != null)
                {
                    var gameLogic = GameLogic.GetFromComponent(initiator);
                    gameLogic?.Server_SendScreenMessageToClientByControlledObject(initiator, text, false);
                }
                else
                    ScreenMessages.Add(text);
                //set can't interact 
                canSwitch = false;
                return;
            }
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgTGlnaHQ0X1VwZGF0ZUV2ZW50KERyZWFtLkNvbXBvbmVudCBzZW5kZXIsIGZsb2F0IGRlbHRhKQp7Cgl2YXIgb2JqID0gKE9iamVjdEluU3BhY2Upc2VuZGVyOwoJdmFyIHRyID0gb2JqLlRyYW5zZm9ybVY7CglvYmouVHJhbnNmb3JtID0gbmV3IFRyYW5zZm9ybSh0ci5Qb3NpdGlvbiwgUXVhdGVybmlvbi5Gcm9tUm90YXRlQnlaKFRpbWUuQ3VycmVudCAqIDAuMjUpLCB0ci5TY2FsZSk7Cn0K")]
public class DynamicClass14D5298E3266364E991AE98B7C50B69C54CD03693A25B8625AEAC2C9C01C58C2
{
    public Dream.CSharpScript Owner;
    public void Light4_UpdateEvent(Dream.Component sender, float delta)
    {
        var obj = (ObjectInSpace)sender;
        var tr = obj.TransformV;
        obj.Transform = new Transform(tr.Position, Quaternion.FromRotateByZ(Time.Current * 0.25), tr.Scale);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgTWVzaEluU3BhY2VBbmltYXRpb25Db250cm9sbGVyX0NhbGN1bGF0ZUJvbmVUcmFuc2Zvcm1zKERyZWFtLk1lc2hJblNwYWNlQW5pbWF0aW9uQ29udHJvbGxlciBzZW5kZXIsIERyZWFtLlNrZWxldG9uQW5pbWF0aW9uVHJhY2suQ2FsY3VsYXRlQm9uZVRyYW5zZm9ybXNJdGVtW10gcmVzdWx0KQp7CgkvL3RvIGVuYWJsZSB0aGlzIGV2ZW50IGhhbmRsZXIgaW4gdGhlIGVkaXRvciBjaGFuZ2UgIldoZW4gRW5hYmxlIiBwcm9wZXJ0eSB0byAiU2ltdWxhdGlvbiB8IEluc3RhbmNlIHwgRWRpdG9yIi4KCS8vY29tcG9uZW50OiBDaGFyYWN0ZXIvTWVzaCBJbiBTcGFjZS9DIyBTY3JpcHQvRXZlbnQgSGFuZGxlciBDYWxjdWxhdGVCb25lVHJhbnNmb3Jtcy4KCQoJdmFyIGJvbmVJbmRleCA9IHNlbmRlci5HZXRCb25lSW5kZXgoIm1peGFtb3JpZzpTcGluZTEiKTsKCWlmKGJvbmVJbmRleCAhPSAtMSkKCXsKCQlyZWYgdmFyIGl0ZW0gPSByZWYgcmVzdWx0W2JvbmVJbmRleF07CgoJCS8vY2FsY3VsYXRlIGJvbmUgb2Zmc2V0CgkJdmFyIGFuZ2xlID0gbmV3IERlZ3JlZSg2MCkgKiBNYXRoLlNpbihUaW1lLkN1cnJlbnQpOyAKCQl2YXIgb2Zmc2V0ID0gTWF0cml4M0YuRnJvbVJvdGF0ZUJ5WSgoZmxvYXQpYW5nbGUuSW5SYWRpYW5zKCkpLlRvUXVhdGVybmlvbigpOwoJCQoJCS8vdXBkYXRlIHRoZSBib25lCgkJaXRlbS5Sb3RhdGlvbiAqPSBvZmZzZXQ7Cgl9CQp9Cg==")]
public class DynamicClass0331AF92F2FAD095DB6B859B615AECD90CBCB108613166CAB84088A0A3C0BC27
{
    public Dream.CSharpScript Owner;
    public void MeshInSpaceAnimationController_CalculateBoneTransforms(Dream.MeshInSpaceAnimationController sender, Dream.SkeletonAnimationTrack.CalculateBoneTransformsItem[] result)
    {
        //to enable this event handler in the editor change "When Enable" property to "Simulation | Instance | Editor".
        //component: Character/Mesh In Space/C# Script/Event Handler CalculateBoneTransforms.
        var boneIndex = sender.GetBoneIndex("mixamorig:Spine1");
        if (boneIndex != -1)
        {
            ref var item = ref result[boneIndex];
            //calculate bone offset
            var angle = new Degree(60) * Math.Sin(Time.Current);
            var offset = Matrix3F.FromRotateByY((float)angle.InRadians()).ToQuaternion();
            //update the bone
            item.Rotation *= offset;
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgU0ZDcmF0ZTFfVXBkYXRlRXZlbnQoRHJlYW0uQ29tcG9uZW50IHNlbmRlciwgZmxvYXQgZGVsdGEpCnsKCXZhciBtZXNoSW5TcGFjZSA9IChNZXNoSW5TcGFjZSlzZW5kZXI7CgkKCS8vdXNlIG1lc2ggb2YgdGhlIGNvbXBvbmVudAoJdmFyIG1lc2ggPSBtZXNoSW5TcGFjZS5NZXNoLlZhbHVlOwoJCgl2YXIgZGlzdGFuY2VTdGVwcyA9IDU7Cgl2YXIgYW5nbGVTdGVwcyA9IDg7CgoJdmFyIGFkZGl0aW9uYWxJdGVtcyA9IG5ldyBNZXNoSW5TcGFjZS5BZGRpdGlvbmFsSXRlbVtkaXN0YW5jZVN0ZXBzICogYW5nbGVTdGVwc107CgoJaW50IGN1cnJlbnRJbmRleCA9IDA7CgoJZm9yIChpbnQgZGlzdGFuY2VTdGVwID0gMDsgZGlzdGFuY2VTdGVwIDwgZGlzdGFuY2VTdGVwczsgZGlzdGFuY2VTdGVwKyspCgl7CgkJdmFyIGRpc3RhbmNlID0gKGRvdWJsZSlkaXN0YW5jZVN0ZXAgKiAxLjBmOwoKCQlmb3IgKGludCBhbmdsZVN0ZXAgPSAwOyBhbmdsZVN0ZXAgPCBhbmdsZVN0ZXBzOyBhbmdsZVN0ZXArKykKCQl7CgkJCXZhciBhbmdsZSA9IE1hdGguUEkgKiAyICogYW5nbGVTdGVwIC8gYW5nbGVTdGVwcyArIFRpbWUuQ3VycmVudCAqIDAuNTsKCgkJCXZhciBwb3MgPSBuZXcgVmVjdG9yMyhNYXRoLkNvcyhhbmdsZSksIE1hdGguU2luKGFuZ2xlKSwgMCkgKiBkaXN0YW5jZTsKCQkJdmFyIHJvdCA9IFF1YXRlcm5pb24uSWRlbnRpdHk7CgkJCXZhciBzY2wgPSBuZXcgVmVjdG9yMygwLjMgLyBkaXN0YW5jZSwgMC4zIC8gZGlzdGFuY2UsIDAuMyAvIGRpc3RhbmNlKTsKCgkJCWFkZGl0aW9uYWxJdGVtc1tjdXJyZW50SW5kZXhdID0gbmV3IE1lc2hJblNwYWNlLkFkZGl0aW9uYWxJdGVtKG1lc2gsIHBvcywgcm90LCBzY2wsIG5ldyBDb2xvclZhbHVlKDEsIDEsIDApKTsKCQkJY3VycmVudEluZGV4Kys7CgkJfQoJfQoKCS8qCgl2YXIgYWRkaXRpb25hbEl0ZW1zID0gbmV3IE1lc2hJblNwYWNlLkFkZGl0aW9uYWxJdGVtWzFdOwoJcmVmIHZhciBpdGVtID0gcmVmIGFkZGl0aW9uYWxJdGVtc1swXTsKCWl0ZW0uTWVzaCA9IG1lc2g7CglpdGVtLlBvc2l0aW9uID0gbmV3IFZlY3RvcjMoMSwgMCwgMCk7CglpdGVtLlJvdGF0aW9uID0gUXVhdGVybmlvbi5JZGVudGl0eTs7CglpdGVtLlNjYWxlID0gbmV3IFZlY3RvcjMoLjIsIC4yLCAuMik7CglpdGVtLkNvbG9yID0gbmV3IENvbG9yVmFsdWUoMSwgMSwgMCk7CgkqLwoKCW1lc2hJblNwYWNlLkFkZGl0aW9uYWxJdGVtcyA9IGFkZGl0aW9uYWxJdGVtczsKCgoJLy91cGRhdGUgYm91bmRzIHdoZW4gbmVlZCB1cGRhdGUKCXsKCQl2YXIgdHIgPSBtZXNoSW5TcGFjZS5UcmFuc2Zvcm1WOwoJCXZhciBib3VuZHMgPSBuZXcgQm91bmRzKC00LCAtNCwgLTAuNSwgNCwgNCwgMC41KTsKCQl2YXIgYm94ID0gbmV3IEJveChib3VuZHMsIHRyLlBvc2l0aW9uLCB0ci5Sb3RhdGlvbi5Ub01hdHJpeDMoKSk7CgkJbWVzaEluU3BhY2UuU3BhY2VCb3VuZHNPdmVycmlkZSA9IG5ldyBTcGFjZUJvdW5kcyhib3guVG9Cb3VuZHMoKSk7CgkJbWVzaEluU3BhY2UuU3BhY2VCb3VuZHNVcGRhdGUoKTsKCX0KfQo=")]
public class DynamicClass10C76E722523D842BF198BC79F79E3A974EF561C6E0BAF353ADAF723A3AA7E87
{
    public Dream.CSharpScript Owner;
    public void SFCrate1_UpdateEvent(Dream.Component sender, float delta)
    {
        var meshInSpace = (MeshInSpace)sender;
        //use mesh of the component
        var mesh = meshInSpace.Mesh.Value;
        var distanceSteps = 5;
        var angleSteps = 8;
        var additionalItems = new MeshInSpace.AdditionalItem[distanceSteps * angleSteps];
        int currentIndex = 0;
        for (int distanceStep = 0; distanceStep < distanceSteps; distanceStep++)
        {
            var distance = (double)distanceStep * 1.0f;
            for (int angleStep = 0; angleStep < angleSteps; angleStep++)
            {
                var angle = Math.PI * 2 * angleStep / angleSteps + Time.Current * 0.5;
                var pos = new Vector3(Math.Cos(angle), Math.Sin(angle), 0) * distance;
                var rot = Quaternion.Identity;
                var scl = new Vector3(0.3 / distance, 0.3 / distance, 0.3 / distance);
                additionalItems[currentIndex] = new MeshInSpace.AdditionalItem(mesh, pos, rot, scl, new ColorValue(1, 1, 0));
                currentIndex++;
            }
        }

        /*
	var additionalItems = new MeshInSpace.AdditionalItem[1];
	ref var item = ref additionalItems[0];
	item.Mesh = mesh;
	item.Position = new Vector3(1, 0, 0);
	item.Rotation = Quaternion.Identity;;
	item.Scale = new Vector3(.2, .2, .2);
	item.Color = new ColorValue(1, 1, 0);
	*/
        meshInSpace.AdditionalItems = additionalItems;
        //update bounds when need update
        {
            var tr = meshInSpace.TransformV;
            var bounds = new Bounds(-4, -4, -0.5, 4, 4, 0.5);
            var box = new Box(bounds, tr.Position, tr.Rotation.ToMatrix3());
            meshInSpace.SpaceBoundsOverride = new SpaceBounds(box.ToBounds());
            meshInSpace.SpaceBoundsUpdate();
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgUGFpbnRMYXllcl9VcGRhdGVFdmVudChEcmVhbS5Db21wb25lbnQgc2VuZGVyLCBmbG9hdCBkZWx0YSkKewoJdmFyIGxheWVyID0gKFBhaW50TGF5ZXIpc2VuZGVyOwoJbGF5ZXIuTWF0ZXJpYWxDb2xvciA9IG5ldyBDb2xvclZhbHVlKDEsIDEsIDEsIE1hdGhFeC5TaW4oVGltZS5DdXJyZW50KSAqIDAuNSArIDAuNSk7Cn0K")]
public class DynamicClass07EA5DFF568831F11E686D6B3BA8CF32D254CA081E05268D1E05765C2B7F5233
{
    public Dream.CSharpScript Owner;
    public void PaintLayer_UpdateEvent(Dream.Component sender, float delta)
    {
        var layer = (PaintLayer)sender;
        layer.MaterialColor = new ColorValue(1, 1, 1, MathEx.Sin(Time.Current) * 0.5 + 0.5);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgUGFpbnRMYXllcl9VcGRhdGVFdmVudChEcmVhbS5Db21wb25lbnQgc2VuZGVyLCBmbG9hdCBkZWx0YSkKewoJdmFyIGxheWVyID0gKFBhaW50TGF5ZXIpc2VuZGVyOwoJbGF5ZXIuTWF0ZXJpYWxDb2xvciA9IG5ldyBDb2xvclZhbHVlKDEsIDEsIDEsIE1hdGhFeC5Db3MoVGltZS5DdXJyZW50KSAqIDAuNSArIDAuNSk7Cn0K")]
public class DynamicClass1CE590FAE1C8D2BBD1DEC8F4B2DB71EA7754AEF1337C35A448DCE375554F7969
{
    public Dream.CSharpScript Owner;
    public void PaintLayer_UpdateEvent(Dream.Component sender, float delta)
    {
        var layer = (PaintLayer)sender;
        layer.MaterialColor = new ColorValue(1, 1, 1, MathEx.Cos(Time.Current) * 0.5 + 0.5);
    }
}

[CSharpScriptGeneratedAttribute("VHJhbnNmb3JtIE1ldGhvZCgpCnsKCXZhciBhbmdsZSA9IEVuZ2luZUFwcC5FbmdpbmVUaW1lICogLTEuMDsKCXZhciBvZmZzZXQgPSBuZXcgVmVjdG9yMyhNYXRoLkNvcyhhbmdsZSksIE1hdGguU2luKGFuZ2xlKSwgMCkgKiAyLjA7Cgl2YXIgbG9va1RvID0gbmV3IFZlY3RvcjMoMTEuNzM3NDgzOTEyNDgyNywgLTAuMDUxNzc2NzUwMzI0MzksIC0xNC44MDkyNzU1ODI1MDkyKTsKCXZhciBsb29rQXQgPSBRdWF0ZXJuaW9uLkxvb2tBdCgtb2Zmc2V0LCBuZXcgVmVjdG9yMygwLDAsMSkpOwoJCglyZXR1cm4gbmV3IFRyYW5zZm9ybSggbG9va1RvICsgb2Zmc2V0LCBsb29rQXQsIFZlY3RvcjMuT25lICk7Cn0K")]
public class DynamicClass18A7B3363998B96C0E6D19CE157D3F0E05EA2CD7494616F26C28412469E21318
{
    public Dream.CSharpScript Owner;
    Transform Method()
    {
        var angle = EngineApp.EngineTime * -1.0;
        var offset = new Vector3(Math.Cos(angle), Math.Sin(angle), 0) * 2.0;
        var lookTo = new Vector3(11.7374839124827, -0.05177675032439, -14.8092755825092);
        var lookAt = Quaternion.LookAt(-offset, new Vector3(0, 0, 1));
        return new Transform(lookTo + offset, lookAt, Vector3.One);
    }
}

[CSharpScriptGeneratedAttribute("VHJhbnNmb3JtIE1ldGhvZCgpCnsKCXZhciBhbmdsZSA9IEVuZ2luZUFwcC5FbmdpbmVUaW1lICogMS4zOwoJdmFyIG9mZnNldCA9IG5ldyBWZWN0b3IzKE1hdGguQ29zKGFuZ2xlKSwgTWF0aC5TaW4oYW5nbGUpLCAwKSAqIDIuMDsKCXZhciBsb29rVG8gPSBuZXcgVmVjdG9yMygxMS43Mzc0ODM5MTI0ODI3LCAtMC4wNTE3NzY3NTAzMjQzOSwgLTE1LjUwOTI3NTU4MjUwOTIpOwoJdmFyIGxvb2tBdCA9IFF1YXRlcm5pb24uTG9va0F0KC1vZmZzZXQsIG5ldyBWZWN0b3IzKDAsMCwxKSk7CgkKCXJldHVybiBuZXcgVHJhbnNmb3JtKCBsb29rVG8gKyBvZmZzZXQsIGxvb2tBdCwgbmV3IFZlY3RvcjMoMC41LDAuNSwwLjUpICk7Cn0K")]
public class DynamicClass4E5C224DE2D6FE23DDD4DAFC8B01F3FBD396357061CC49E0F8B9445FCDE75B0F
{
    public Dream.CSharpScript Owner;
    Transform Method()
    {
        var angle = EngineApp.EngineTime * 1.3;
        var offset = new Vector3(Math.Cos(angle), Math.Sin(angle), 0) * 2.0;
        var lookTo = new Vector3(11.7374839124827, -0.05177675032439, -15.5092755825092);
        var lookAt = Quaternion.LookAt(-offset, new Vector3(0, 0, 1));
        return new Transform(lookTo + offset, lookAt, new Vector3(0.5, 0.5, 0.5));
    }
}

[CSharpScriptGeneratedAttribute("VHJhbnNmb3JtIE1ldGhvZCgpCnsKCXZhciBhbmdsZSA9IEVuZ2luZUFwcC5FbmdpbmVUaW1lICogNTsKCXZhciByb3RhdGlvbiA9IFF1YXRlcm5pb24uRnJvbVJvdGF0ZUJ5WihhbmdsZSk7CgoJcmV0dXJuIG5ldyBUcmFuc2Zvcm0obmV3IFZlY3RvcjMoMTEuNzM3NCwgLTAuMDUxNywgLTE2LjMwNzEpLCByb3RhdGlvbiwgbmV3IFZlY3RvcjMoMC40LCAwLjQsIDAuNCkpOwp9Cg==")]
public class DynamicClass59F5160527C220D61121765812535F715E795B3A07FE6A450DEEFCC0746F11D5
{
    public Dream.CSharpScript Owner;
    Transform Method()
    {
        var angle = EngineApp.EngineTime * 5;
        var rotation = Quaternion.FromRotateByZ(angle);
        return new Transform(new Vector3(11.7374, -0.0517, -16.3071), rotation, new Vector3(0.4, 0.4, 0.4));
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgUGF0aGZpbmRpbmdHZW9tZXRyeV9VcGRhdGVFdmVudChEcmVhbS5Db21wb25lbnQgc2VuZGVyLCBmbG9hdCBkZWx0YSkKewoJdmFyIG9iaiA9IChPYmplY3RJblNwYWNlKXNlbmRlcjsKCXZhciBzb3VyY2VUcmFuc2Zvcm0gPSBvYmouVHJhbnNmb3JtLlZhbHVlOwoJdmFyIHJvdGF0aW9uID0gUXVhdGVybmlvbi5Gcm9tUm90YXRlQnlaKCBFbmdpbmVBcHAuRW5naW5lVGltZSAqIDAuMiApOwoJb2JqLlRyYW5zZm9ybSA9IG5ldyBUcmFuc2Zvcm0oIHNvdXJjZVRyYW5zZm9ybS5Qb3NpdGlvbiwgcm90YXRpb24sIHNvdXJjZVRyYW5zZm9ybS5TY2FsZSApOyAKfQo=")]
public class DynamicClass7605F25E9754C0DEEF63743E2A841DD7A46F31F774B19E3D23C21D7AE7B10182
{
    public Dream.CSharpScript Owner;
    public void PathfindingGeometry_UpdateEvent(Dream.Component sender, float delta)
    {
        var obj = (ObjectInSpace)sender;
        var sourceTransform = obj.Transform.Value;
        var rotation = Quaternion.FromRotateByZ(EngineApp.EngineTime * 0.2);
        obj.Transform = new Transform(sourceTransform.Position, rotation, sourceTransform.Scale);
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgRGVmYXVsdEdhdGVfVXBkYXRlRXZlbnQoRHJlYW0uQ29tcG9uZW50IHNlbmRlciwgZmxvYXQgZGVsdGEpCnsKCXZhciBnYXRlID0gc2VuZGVyIGFzIEdhdGU7CgoJLy91cGRhdGUgb3BlbmVkIGdhdGUgc3RhdGUKCWlmKCBFbmdpbmVBcHAuRW5naW5lVGltZSAlIDEwIDwgNSApCgkJZ2F0ZS5EZXNpcmVkU3RhdGUgPSAwOwoJZWxzZQoJCWdhdGUuRGVzaXJlZFN0YXRlID0gMTsKCQoJLy91cGRhdGUgcGF0aGZpbmRpbmcgZ2VvbWV0cnkKCXZhciBwYXRoZmluZGluZ0dlb21ldHJ5ID0gc2VuZGVyLkdldENvbXBvbmVudDxQYXRoZmluZGluZ0dlb21ldHJ5PigpOwkKCWlmKCBwYXRoZmluZGluZ0dlb21ldHJ5ICE9IG51bGwgKQoJCXBhdGhmaW5kaW5nR2VvbWV0cnkuRW5hYmxlZCA9ICFnYXRlLklzT3BlbjsKfQo=")]
public class DynamicClass4AF25714136A828962F1F289C9F602CDE9555E96D21F3C87D34382E8AAA2ABDF
{
    public Dream.CSharpScript Owner;
    public void DefaultGate_UpdateEvent(Dream.Component sender, float delta)
    {
        var gate = sender as Gate;
        //update opened gate state
        if (EngineApp.EngineTime % 10 < 5)
            gate.DesiredState = 0;
        else
            gate.DesiredState = 1;
        //update pathfinding geometry
        var pathfindingGeometry = sender.GetComponent<PathfindingGeometry>();
        if (pathfindingGeometry != null)
            pathfindingGeometry.Enabled = !gate.IsOpen;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQm94MTJfVXBkYXRlRXZlbnQoRHJlYW0uQ29tcG9uZW50IHNlbmRlciwgZmxvYXQgZGVsdGEpCnsJCgl2YXIgb2JqID0gKE9iamVjdEluU3BhY2Upc2VuZGVyOwoJdmFyIHNvdXJjZVRyYW5zZm9ybSA9IG9iai5UcmFuc2Zvcm0uVmFsdWU7Cgl2YXIgcm90YXRpb24gPSBRdWF0ZXJuaW9uLkZyb21Sb3RhdGVCeVooIEVuZ2luZUFwcC5FbmdpbmVUaW1lICogMC4yICk7CglvYmouVHJhbnNmb3JtID0gbmV3IFRyYW5zZm9ybSggc291cmNlVHJhbnNmb3JtLlBvc2l0aW9uLCByb3RhdGlvbiwgc291cmNlVHJhbnNmb3JtLlNjYWxlICk7IAp9Cg==")]
public class DynamicClassF7D10F4C34A979904F91B0E35C22CE09BE39194BEC4691F3795E2A43A2BB623E
{
    public Dream.CSharpScript Owner;
    public void Box12_UpdateEvent(Dream.Component sender, float delta)
    {
        var obj = (ObjectInSpace)sender;
        var sourceTransform = obj.Transform.Value;
        var rotation = Quaternion.FromRotateByZ(EngineApp.EngineTime * 0.2);
        obj.Transform = new Transform(sourceTransform.Position, rotation, sourceTransform.Scale);
    }
}

[CSharpScriptGeneratedAttribute("c3RhdGljIGJvb2wgbmVhckNhbWVyYTsKc3RhdGljIGJvb2wgYWRkaXRpb25hbExpZ2h0cyA9IHRydWU7CnN0YXRpYyBib29sIHNoYWRvd3MgPSB0cnVlOwoKcHVibGljIHZvaWQgR2FtZU1vZGVfUmVuZGVyVUkoRHJlYW0uR2FtZU1vZGUgc2VuZGVyLCBEcmVhbS5DYW52YXNSZW5kZXJlciByZW5kZXJlcikKewoJdmFyIGxpbmVzID0gbmV3IExpc3Q8c3RyaW5nPigpOwoKCWxpbmVzLkFkZCgiQyAtIHN3aXRjaCBjYW1lcmEiKTsKCWxpbmVzLkFkZCgiTCAtIGFkZGl0aW9uYWwgbGlnaHRzIik7CglsaW5lcy5BZGQoIkggLSBzaGFkb3dzIik7CglsaW5lcy5BZGQoIiIpOwoJbGluZXMuQWRkKCJGNyAtIGZyZWUgY2FtZXJhIik7CglsaW5lcy5BZGQoIlcgQSBTIEQgUSBFIC0gZnJlZSBjYW1lcmEgY29udHJvbCIpOwoJbGluZXMuQWRkKCIiKTsKCWxpbmVzLkFkZCgiWW91IGFsc28gY2FuIHBsYXkgd2l0aCBhbnRpYWxpYXNpbmcgYW5kIG90aGVyIHNldHRpbmdzIGZyb20gT3B0aW9ucyAoRXNjKSIpOwoKCXZhciBmb250U2l6ZSA9IHJlbmRlcmVyLkRlZmF1bHRGb250U2l6ZTsKCXZhciBvZmZzZXQgPSBuZXcgVmVjdG9yMihmb250U2l6ZSAqIHJlbmRlcmVyLkFzcGVjdFJhdGlvSW52ICogMC44LCAwLjgpOwoKCS8vZHJhdyBiYWNrZ3JvdW5kCgl7CgkJdmFyIG1heExlbmd0aCA9IDAuMDsKCQlmb3JlYWNoICh2YXIgbGluZSBpbiBsaW5lcykKCQl7CgkJCXZhciBsZW5ndGggPSByZW5kZXJlci5EZWZhdWx0Rm9udC5HZXRUZXh0TGVuZ3RoKGZvbnRTaXplLCByZW5kZXJlciwgbGluZSk7CgkJCWlmIChsZW5ndGggPiBtYXhMZW5ndGgpCgkJCQltYXhMZW5ndGggPSBsZW5ndGg7CgkJfQoJCXZhciByZWN0ID0gb2Zmc2V0ICsgbmV3IFJlY3RhbmdsZSgwLCAwLCBtYXhMZW5ndGgsIGZvbnRTaXplICogbGluZXMuQ291bnQpOwoJCXJlY3QuRXhwYW5kKG5ldyBWZWN0b3IyKGZvbnRTaXplICogMC4yLCBmb250U2l6ZSAqIDAuMiAqIHJlbmRlcmVyLkFzcGVjdFJhdGlvKSk7CgkJcmVuZGVyZXIuQWRkUXVhZChyZWN0LCBuZXcgQ29sb3JWYWx1ZSgwLCAwLCAwLCAwLjc1KSk7Cgl9CgoJLy9kcmF3IHRleHQgCglDYW52YXNSZW5kZXJlclV0aWxpdHkuQWRkVGV4dExpbmVzV2l0aFNoYWRvdyhyZW5kZXJlci5WaWV3cG9ydEZvclNjcmVlbkNhbnZhc1JlbmRlcmVyLCByZW5kZXJlci5EZWZhdWx0Rm9udCwgcmVuZGVyZXIuRGVmYXVsdEZvbnRTaXplLCBsaW5lcywgbmV3IFJlY3RhbmdsZShvZmZzZXQuWCwgb2Zmc2V0LlksIDEsIDEpLCBFSG9yaXpvbnRhbEFsaWdubWVudC5MZWZ0LCBFVmVydGljYWxBbGlnbm1lbnQuVG9wLCBuZXcgQ29sb3JWYWx1ZSgxLCAxLCAxKSk7Cn0KCnB1YmxpYyB2b2lkIEdhbWVNb2RlX0lucHV0TWVzc2FnZUV2ZW50KERyZWFtLkdhbWVNb2RlIHNlbmRlciwgRHJlYW0uSW5wdXRNZXNzYWdlIG1lc3NhZ2UpCnsKCXZhciBrZXlEb3duID0gbWVzc2FnZSBhcyBJbnB1dE1lc3NhZ2VLZXlEb3duOwoJaWYgKGtleURvd24gIT0gbnVsbCkKCXsKCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuQykKCQl7CgkJCS8vdXBkYXRlIGNhbWVyYSBzZXR0aW5ncwoJCQluZWFyQ2FtZXJhID0gIW5lYXJDYW1lcmE7CgoJCQkvL3VwZGF0ZSBjYW1lcmEKCQkJdmFyIHNjZW5lID0gc2VuZGVyLkZpbmRQYXJlbnQ8U2NlbmU+KCk7CgkJCXNjZW5lLkNhbWVyYURlZmF1bHQgPSBzY2VuZS5HZXRDb21wb25lbnQ8Q2FtZXJhPihuZWFyQ2FtZXJhID8gIkNhbWVyYSBOZWFyIiA6ICJDYW1lcmEgRmFyIik7CgkJCVNpbXVsYXRpb25BcHAuTWFpblZpZXdwb3J0Lk5vdGlmeUluc3RhbnRDYW1lcmFNb3ZlbWVudCgpOwoKCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0KCgkJaWYgKGtleURvd24uS2V5ID09IEVLZXlzLkwpCgkJewoJCQlhZGRpdGlvbmFsTGlnaHRzID0gIWFkZGl0aW9uYWxMaWdodHM7CgoJCQl2YXIgc2NlbmUgPSBzZW5kZXIuRmluZFBhcmVudDxTY2VuZT4oKTsKCgkJCWZvcmVhY2ggKHZhciBsaWdodCBpbiBzY2VuZS5HZXRDb21wb25lbnRzPExpZ2h0PigpKQoJCQl7CgkJCQlpZiAobGlnaHQuTmFtZSA9PSAiTGlnaHQiIHx8IGxpZ2h0Lk5hbWUuQ29udGFpbnMoIkxpZ2h0ICIpKQoJCQkJCWxpZ2h0LkVuYWJsZWQgPSBhZGRpdGlvbmFsTGlnaHRzOwoJCQl9CgoJCQltZXNzYWdlLkhhbmRsZWQgPSB0cnVlOwoJCQlyZXR1cm47CgkJfQoKCQlpZiAoa2V5RG93bi5LZXkgPT0gRUtleXMuSCkKCQl7CgkJCXNoYWRvd3MgPSAhc2hhZG93czsKCgkJCXZhciBzY2VuZSA9IHNlbmRlci5GaW5kUGFyZW50PFNjZW5lPigpOwoJCQl2YXIgcGlwZWxpbmUgPSBzY2VuZS5HZXRDb21wb25lbnQ8UmVuZGVyaW5nUGlwZWxpbmVfQmFzaWM+KCk7CgkJCXBpcGVsaW5lLlNoYWRvd3MgPSBzaGFkb3dzOwoKCQkJbWVzc2FnZS5IYW5kbGVkID0gdHJ1ZTsKCQkJcmV0dXJuOwoJCX0KCX0KfQo=")]
public class DynamicClassCAE7FF0F4CA6BDD01482BBA3B371EBE33B1BD23A8AE15B122B1B4BF7A638FC4E
{
    public Dream.CSharpScript Owner;
    static bool nearCamera;
    static bool additionalLights = true;
    static bool shadows = true;
    public void GameMode_RenderUI(Dream.GameMode sender, Dream.CanvasRenderer renderer)
    {
        var lines = new List<string>();
        lines.Add("C - switch camera");
        lines.Add("L - additional lights");
        lines.Add("H - shadows");
        lines.Add("");
        lines.Add("F7 - free camera");
        lines.Add("W A S D Q E - free camera control");
        lines.Add("");
        lines.Add("You also can play with antialiasing and other settings from Options (Esc)");
        var fontSize = renderer.DefaultFontSize;
        var offset = new Vector2(fontSize * renderer.AspectRatioInv * 0.8, 0.8);
        //draw background
        {
            var maxLength = 0.0;
            foreach (var line in lines)
            {
                var length = renderer.DefaultFont.GetTextLength(fontSize, renderer, line);
                if (length > maxLength)
                    maxLength = length;
            }

            var rect = offset + new Rectangle(0, 0, maxLength, fontSize * lines.Count);
            rect.Expand(new Vector2(fontSize * 0.2, fontSize * 0.2 * renderer.AspectRatio));
            renderer.AddQuad(rect, new ColorValue(0, 0, 0, 0.75));
        }

        //draw text 
        CanvasRendererUtility.AddTextLinesWithShadow(renderer.ViewportForScreenCanvasRenderer, renderer.DefaultFont, renderer.DefaultFontSize, lines, new Rectangle(offset.X, offset.Y, 1, 1), EHorizontalAlignment.Left, EVerticalAlignment.Top, new ColorValue(1, 1, 1));
    }

    public void GameMode_InputMessageEvent(Dream.GameMode sender, Dream.InputMessage message)
    {
        var keyDown = message as InputMessageKeyDown;
        if (keyDown != null)
        {
            if (keyDown.Key == EKeys.C)
            {
                //update camera settings
                nearCamera = !nearCamera;
                //update camera
                var scene = sender.FindParent<Scene>();
                scene.CameraDefault = scene.GetComponent<Camera>(nearCamera ? "Camera Near" : "Camera Far");
                SimulationApp.MainViewport.NotifyInstantCameraMovement();
                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.L)
            {
                additionalLights = !additionalLights;
                var scene = sender.FindParent<Scene>();
                foreach (var light in scene.GetComponents<Light>())
                {
                    if (light.Name == "Light" || light.Name.Contains("Light "))
                        light.Enabled = additionalLights;
                }

                message.Handled = true;
                return;
            }

            if (keyDown.Key == EKeys.H)
            {
                shadows = !shadows;
                var scene = sender.FindParent<Scene>();
                var pipeline = scene.GetComponent<RenderingPipeline_Basic>();
                pipeline.Shadows = shadows;
                message.Handled = true;
                return;
            }
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgX1NpbXVsYXRpb25TdGVwKERyZWFtLkNvbXBvbmVudCBvYmopCnsKCWZvcmVhY2ggKHZhciBsaWdodCBpbiBvYmouR2V0Q29tcG9uZW50czxMaWdodD4oKSkKCXsKCQkvL3NraXAgQW1iaWVudCBMaWdodCwgRGlyZWN0aW9uYWwgTGlnaHQKCQlpZiAobGlnaHQuTmFtZSA9PSAiQW1iaWVudCBMaWdodCIgfHwgbGlnaHQuTmFtZSA9PSAiRGlyZWN0aW9uYWwgTGlnaHQiKQoJCQljb250aW51ZTsKCgkJdmFyIHNwZWVkID0gMC4zOwoKCQl2YXIgdXAgPSBuZXcgVmVjdG9yMyhNYXRoLkNvcyhUaW1lLkN1cnJlbnQgKiBzcGVlZCksIE1hdGguU2luKFRpbWUuQ3VycmVudCAqIHNwZWVkKSwgMCkuR2V0Tm9ybWFsaXplKCk7CgkJdmFyIGRpciA9IG5ldyBWZWN0b3IzKDAsIDAsIC0xKTsKCgkJdmFyIG5ld1JvdGF0aW9uID0gUXVhdGVybmlvbi5Mb29rQXQoZGlyLCB1cCk7CgoJCWxpZ2h0LlRyYW5zZm9ybSA9IG5ldyBUcmFuc2Zvcm0obGlnaHQuVHJhbnNmb3JtVi5Qb3NpdGlvbiwgbmV3Um90YXRpb24pOwoKCQkvL3ZhciBuZXdSb3RhdGlvbiA9IFF1YXRlcm5pb24uRnJvbVJvdGF0ZUJ5WihUaW1lLkN1cnJlbnQpOwoJfQp9Cg==")]
public class DynamicClass583893A8B90833FA96B42B8364BA7A4BE3964ABA0A93A4DA8D2737670E973A45
{
    public Dream.CSharpScript Owner;
    public void _SimulationStep(Dream.Component obj)
    {
        foreach (var light in obj.GetComponents<Light>())
        {
            //skip Ambient Light, Directional Light
            if (light.Name == "Ambient Light" || light.Name == "Directional Light")
                continue;
            var speed = 0.3;
            var up = new Vector3(Math.Cos(Time.Current * speed), Math.Sin(Time.Current * speed), 0).GetNormalize();
            var dir = new Vector3(0, 0, -1);
            var newRotation = Quaternion.LookAt(dir, up);
            light.Transform = new Transform(light.TransformV.Position, newRotation);
        //var newRotation = Quaternion.FromRotateByZ(Time.Current);
        }
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQ29uc3RyYWludF9TaW11bGF0aW9uU3RlcChEcmVhbS5Db21wb25lbnQgb2JqKQp7CgkvL2dldCBvYmplY3RzCgl2YXIgY29uc3RyYWludCA9IChDb25zdHJhaW50X1NpeERPRilvYmo7Cgl2YXIgc2NlbmUgPSBjb25zdHJhaW50LlBhcmVudFNjZW5lOwoJdmFyIHNwaGVyZSA9IHNjZW5lLkdldENvbXBvbmVudCgiU3BoZXJlIikgYXMgTWVzaEluU3BhY2U7CgoJLy91cGRhdGUgbW90b3IKCXZhciBsb29rVG8gPSBzcGhlcmUuVHJhbnNmb3JtVi5Qb3NpdGlvbjsKCXZhciBsb29rRnJvbSA9IGNvbnN0cmFpbnQuVHJhbnNmb3JtVi5Qb3NpdGlvbjsKCXZhciBkaWZmID0gbG9va1RvIC0gbG9va0Zyb207Cgljb25zdHJhaW50LkFuZ3VsYXJaQXhpc01vdG9yVGFyZ2V0ID0gTWF0aEV4LlJhZGlhblRvRGVncmVlKE1hdGhFeC5BdGFuMihkaWZmLlksIGRpZmYuWCkpOwp9Cg==")]
public class DynamicClassCBCC7C7844B74D8F2099247B1C506706118B5C019401C729A06F7464B7E91894
{
    public Dream.CSharpScript Owner;
    public void Constraint_SimulationStep(Dream.Component obj)
    {
        //get objects
        var constraint = (Constraint_SixDOF)obj;
        var scene = constraint.ParentScene;
        var sphere = scene.GetComponent("Sphere") as MeshInSpace;
        //update motor
        var lookTo = sphere.TransformV.Position;
        var lookFrom = constraint.TransformV.Position;
        var diff = lookTo - lookFrom;
        constraint.AngularZAxisMotorTarget = MathEx.RadianToDegree(MathEx.Atan2(diff.Y, diff.X));
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgQm94MTBfVXBkYXRlRXZlbnQoRHJlYW0uQ29tcG9uZW50IHNlbmRlciwgZmxvYXQgZGVsdGEpCnsKCXZhciBvYmogPSAoT2JqZWN0SW5TcGFjZSlzZW5kZXI7CgoJdmFyIHRyID0gb2JqLlRyYW5zZm9ybVY7Cgl2YXIgbmV3VHIgPSB0ci5VcGRhdGVSb3RhdGlvbihRdWF0ZXJuaW9uLkZyb21Sb3RhdGVCeVooRW5naW5lQXBwLkVuZ2luZVRpbWUgLyAyKSk7CglvYmouVHJhbnNmb3JtID0gbmV3VHI7Cn0K")]
public class DynamicClassDB412880E0167C5EDD8C48324DAE5664F4A27D095B3FCD0047A613EADD7ACA61
{
    public Dream.CSharpScript Owner;
    public void Box10_UpdateEvent(Dream.Component sender, float delta)
    {
        var obj = (ObjectInSpace)sender;
        var tr = obj.TransformV;
        var newTr = tr.UpdateRotation(Quaternion.FromRotateByZ(EngineApp.EngineTime / 2));
        obj.Transform = newTr;
    }
}

[CSharpScriptGeneratedAttribute("cHVibGljIHZvaWQgX1VwZGF0ZUV2ZW50KERyZWFtLkNvbXBvbmVudCBzZW5kZXIsIGZsb2F0IGRlbHRhKQp7Cgl0cnkKCXsKCQl2YXIgYWxsID0gVGltZS5DdXJyZW50ICUgOCA+IDQuMDsKCQkKCQlmb3JlYWNoKHZhciBzZW5zb3IgaW4gc2VuZGVyLkdldENvbXBvbmVudHM8U2Vuc29yPigpKQoJCXsKCQkJc2Vuc29yLk1vZGUgPSBhbGwgPyBTZW5zb3IuTW9kZUVudW0uQWxsT2JqZWN0cyA6IFNlbnNvci5Nb2RlRW51bS5PbmVDbG9zZXN0T2JqZWN0OwoJCX0KCX0KCWNhdGNoKEV4Y2VwdGlvbiBlKQoJewoJCUxvZy5XYXJuaW5nKGUuTWVzc2FnZSk7Cgl9CQp9Cg==")]
public class DynamicClassA3FFEB76E2DDBA978B6E630E81648665869C3C93BE2C2FB07F3BA47FCA7093D8
{
    public Dream.CSharpScript Owner;
    public void _UpdateEvent(Dream.Component sender, float delta)
    {
        try
        {
            var all = Time.Current % 8 > 4.0;
            foreach (var sensor in sender.GetComponents<Sensor>())
            {
                sensor.Mode = all ? Sensor.ModeEnum.AllObjects : Sensor.ModeEnum.OneClosestObject;
            }
        }
        catch (Exception e)
        {
            Log.Warning(e.Message);
        }
    }
}

[CSharpScriptGeneratedAttribute("Y29uc3QgZG91YmxlIHJlc2V0VGltZSA9IDIwOwpkb3VibGUgbGFzdFJlc2V0VGltZTsKRGljdGlvbmFyeTxNZXNoSW5TcGFjZSwgVHJhbnNmb3JtPiBvcmlnaW5hbFRyYW5zZm9ybXMgPSBuZXcgRGljdGlvbmFyeTxNZXNoSW5TcGFjZSwgVHJhbnNmb3JtPigpOwoKcHVibGljIHZvaWQgX1NpbXVsYXRpb25TdGVwKERyZWFtLkNvbXBvbmVudCBvYmopCnsKCS8vc2F2ZSBpbml0aWFsIHN0YXRlIG9mIG9iamVjdHMKCWlmIChsYXN0UmVzZXRUaW1lID09IDApCgl7CgkJbGFzdFJlc2V0VGltZSA9IFRpbWUuQ3VycmVudDsKCQkKCQlmb3JlYWNoICh2YXIgY29tcG9uZW50IGluIFNjZW5lLkdldEZpcnN0KCkuR2V0Q29tcG9uZW50czxNZXNoSW5TcGFjZT4oKSkKCQl7CgkJCWlmIChjb21wb25lbnQuTmFtZS5Db250YWlucygiU0ZDcmF0ZSIpKQoJCQkJb3JpZ2luYWxUcmFuc2Zvcm1zW2NvbXBvbmVudF0gPSBjb21wb25lbnQuVHJhbnNmb3JtLlZhbHVlOwoJCX0KCX0KCgkvL3Jlc2V0CglpZiAobGFzdFJlc2V0VGltZSAhPSAwICYmIFRpbWUuQ3VycmVudCAtIGxhc3RSZXNldFRpbWUgPiByZXNldFRpbWUgKQoJewoJCWxhc3RSZXNldFRpbWUgPSBUaW1lLkN1cnJlbnQ7CgkJCgkJZm9yZWFjaCAodmFyIHBhaXIgaW4gb3JpZ2luYWxUcmFuc2Zvcm1zKQoJCQlwYWlyLktleS5UcmFuc2Zvcm0gPSBwYWlyLlZhbHVlOwoJfQp9Cg==")]
public class DynamicClass49D2DE19488686418F6B8420F7001ADAD8C45BB621C90624E2EF4C67A04D6D97
{
    public Dream.CSharpScript Owner;
    const double resetTime = 20;
    double lastResetTime;
    Dictionary<MeshInSpace, Transform> originalTransforms = new Dictionary<MeshInSpace, Transform>();
    public void _SimulationStep(Dream.Component obj)
    {
        //save initial state of objects
        if (lastResetTime == 0)
        {
            lastResetTime = Time.Current;
            foreach (var component in Scene.GetFirst().GetComponents<MeshInSpace>())
            {
                if (component.Name.Contains("SFCrate"))
                    originalTransforms[component] = component.Transform.Value;
            }
        }

        //reset
        if (lastResetTime != 0 && Time.Current - lastResetTime > resetTime)
        {
            lastResetTime = Time.Current;
            foreach (var pair in originalTransforms)
                pair.Key.Transform = pair.Value;
        }
    }
}
}
#endif
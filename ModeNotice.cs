using UnityEngine;

// Mounted only while a keypress acknowledgement is visible.
public sealed class ModeNotice : MonoBehaviour {
    string message;
    float until;
    public void Show(string text) {
        message=text;
        until=Time.realtimeSinceStartup+2.2f;
        enabled=true;
        Debug.Log("[Dream30] "+text);
    }
    void Update() { if(Time.realtimeSinceStartup>=until) enabled=false; }
    void OnGUI() {
        if(Event.current.type==EventType.Repaint)
            GUI.Box(new Rect((Screen.width-340)*.5f,Screen.height*.12f,340,32),message);
    }
}

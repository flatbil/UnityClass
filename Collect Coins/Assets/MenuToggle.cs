using UnityEngine;
using UnityEngine.UI;

public class MenuToggle : MonoBehaviour
{
    public GameObject menuPanel;

    private bool isMenuActive = false;

    void Start(){
        menuPanel.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)){
            ToggleMenu();
        }
    }

    void ToggleMenu(){
        isMenuActive = !isMenuActive;
        menuPanel.SetActive(isMenuActive);
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


namespace Scenes.MainMenu
{
    public class ButtonScript : MonoBehaviour
    {
        public Canvas canvas;
        
        private GameObject button;
        private TextMeshProUGUI text;
        private MenuScript menu;

        private void Start()
        {
            button = this.GetComponent<GameObject>();
            text = this.GetComponentInChildren<TextMeshProUGUI>();
            menu = canvas.GetComponent<MenuScript>();
        }

        
        
        public void DisplayMainMenu() // Affiche le menu
        {
            NormalText();
            menu.DisplayMenu(0);
        }
        
        public void DisplayMultijoueur() // Affiche le menu multijoueur
        {
            NormalText();
            menu.DisplayMenu(1);
        }

        public void DisplayOptions() // Affiche le menu Options
        {
            NormalText();
            menu.DisplayMenu(2);
        }



        public void FullScreen()
        {
            Screen.fullScreen = true;
        }
        
        public void Windowed()
        {
            Screen.fullScreen = false;
        }



        public void QuitGame()
        {
            Application.Quit();
        }
        
        
        
        public void Underline() // Met le texte du bouton en italique
        {
            text.fontStyle = FontStyles.Underline;
        }

        public void NormalText() // Met le texte du bouton dans on état normal
        {
            text.fontStyle = FontStyles.Normal;
        }
    }
}

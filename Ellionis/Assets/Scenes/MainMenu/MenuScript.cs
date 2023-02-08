using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


namespace Scenes.MainMenu
{
    public class MenuScript : MonoBehaviour
    {
        public Canvas MainMenu;
        public Canvas Multijoueur;
        public Canvas Options;

        private void Start() 
        {
            DisplayMenu(0);
        }

        public void DisplayMenu(byte menu)
        {
            switch (menu)
            // 1: Affiche le menu principal
            // 2: Affiche le menu multijoueur
            // 3: Affiche le menu Options
            {
                case 0:
                    MainMenu.gameObject.SetActive(true);
                    Multijoueur.gameObject.SetActive(false);
                    Options.gameObject.SetActive(false);
                    return;
                
                case 1:
                    Multijoueur.gameObject.SetActive(true);
                    MainMenu.gameObject.SetActive(false);
                    Options.gameObject.SetActive(false);
                    return;
                
                case 2:
                    Options.gameObject.SetActive(true);
                    MainMenu.gameObject.SetActive(false);
                    Multijoueur.gameObject.SetActive(false);
                    return;
                    
            }
        }
    }
}

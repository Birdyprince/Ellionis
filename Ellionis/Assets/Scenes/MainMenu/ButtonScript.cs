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

        private void Start()
        {
            button = this.GetComponent<GameObject>();
            text = this.GetComponentInChildren<TextMeshProUGUI>();
            
            canvas.transform.Find("Multijoueur").gameObject.SetActive(false);
        }

        public void DisplayMainMenu() // Affiche le menu
        {
            NormalText();
            canvas.transform.Find("MainMenu").gameObject.SetActive(true);
            canvas.transform.Find("Multijoueur").gameObject.SetActive(false);
        }
        
        public void DisplayMultijoueur() // Affiche le menu multijoueur
        {
            NormalText();
            canvas.transform.Find("MainMenu").gameObject.SetActive(false);
            canvas.transform.Find("Multijoueur").gameObject.SetActive(true);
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

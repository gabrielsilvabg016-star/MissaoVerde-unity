using Ludus.SDK.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CliqueMemoria : BaseInteracao
{
    private Vector2 posicaoOriginal;
    private new AudioSource audio;
    private GameObject sombras;

    // Controle das cartas selecionadas
    private static Image imgSombra1;
    private static Image imgSombra2;

    // Sprites originais (objetos)
    private static Sprite spriteObjeto1;
    private static Sprite spriteObjeto2;

    // Controle de quantidade e bloqueio
    private static int quantidadeSelecionada = 0;
    private static bool bloqueado = false;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        grupo = GetComponent<CanvasGroup>();
        audio = GetComponentInChildren<AudioSource>();

        colouCerto = false;
        canvas = Controle.configuracao.painelGeral.GetComponent<Canvas>();
    }

    void Start()
    {
        sombras = GameObject.Find("painelSombra");
        AjustarCollider();
    }

    void AjustarCollider()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();

        if (box == null)
            box = gameObject.AddComponent<BoxCollider2D>();

        Image img = GetComponent<Image>();

        if (img.sprite != null)
        {
            float largura = img.sprite.rect.width;
            float altura = img.sprite.rect.height;

            box.size = new Vector2(largura, altura);
            box.offset = Vector2.zero;
        }
    }

    void OuseDown()
    {
        if (bloqueado)
            return;

        if (audio.clip != null)
            audio.Play();

        if (Controle.configuracao.temLegendaObjeto)
        {
            try
            {
                if (legenda != null && Controle.configuracao.txtLegenda != null)
                    Controle.configuracao.txtLegenda.text = legenda;
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Erro ao carregar legenda.");
                Debug.LogError(ex.GetBaseException());
            }
        }

        Image imgObjeto = GetComponent<Image>();

        // Não permite selecionar a mesma carta duas vezes
        if (imgObjeto == null || imgObjeto.sprite == null)
            return;

        // Guarda o sprite original do objeto
        Sprite spriteOriginal = imgObjeto.sprite;

        string numeroObjeto = spriteOriginal.name.Split('_')[1];

        // Procura a sombra correspondente
        List<Image> imagens = sombras.GetComponentsInChildren<Image>().ToList();

        Image imgSombra = null;

        foreach (Image imagem in imagens)
        {
            if (imagem.sprite != null &&
                imagem.sprite.name == "sombra_" + numeroObjeto)
            {
                imgSombra = imagem;
                break;
            }
        }

        if (imgSombra == null)
        {
            Debug.LogWarning("Sombra correspondente não encontrada!");
            return;
        }

        // Evita selecionar uma carta já aberta
        if (imgSombra == imgSombra1 || imgSombra == imgSombra2)
            return;

        // Vira a carta: objeto -> sombra
        imgSombra.sprite = Resources.Load<Sprite>("sombra_" + numeroObjeto);

        // Registra a primeira seleção
        if (quantidadeSelecionada == 0)
        {
            imgSombra1 = imgSombra;
            spriteObjeto1 = spriteOriginal;

            quantidadeSelecionada++;
        }
        else
        {
            // Registra a segunda seleção
            imgSombra2 = imgSombra;
            spriteObjeto2 = spriteOriginal;

            quantidadeSelecionada++;

            VerificarCartas(imgSombra1, imgSombra2);
        }
    }

    void VerificarCartas(Image sombra1, Image sombra2)
    {
        string numeroSombra1 = sombra1.sprite.name.Split('_')[1];
        string numeroSombra2 = sombra2.sprite.name.Split('_')[1];

        if (numeroSombra1 == numeroSombra2)
        {
            Debug.Log("ACERTO!");

            // Mantém as cartas abertas
            LimparSelecao();
        }
        else
        {
            Debug.Log("ERRO!");

            bloqueado = true;
            StartCoroutine(DesvirarCartas());
        }
    }

    IEnumerator DesvirarCartas()
    {
        yield return new WaitForSeconds(1.5f);

        // Restaura os sprites dos objetos
        imgSombra1.sprite = spriteObjeto1;
        imgSombra2.sprite = spriteObjeto2;

        LimparSelecao();

        bloqueado = false;
    }

    void LimparSelecao()
    {
        imgSombra1 = null;
        imgSombra2 = null;

        spriteObjeto1 = null;
        spriteObjeto2 = null;

        quantidadeSelecionada = 0;
    }
}
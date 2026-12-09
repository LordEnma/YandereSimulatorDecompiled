using System;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CorkboardSchemeScript : MonoBehaviour
{
	[Serializable]
	public class BooleanArray
	{
		public bool[] Boolean;
	}

	public InputManagerScript InputManager;

	public UISprite SchemeSelectWindow;

	public UISprite Darkness;

	public UISprite Reticle;

	public VideoPlayer[] Videos;

	public VideoPlayer Video;

	public UIPanel ExplanationPanel;

	public UIPanel SkipPanel;

	public PromptBarScript PromptBar;

	public GameObject CorkboardPhotos;

	public GameObject CorkboardLight;

	public GameObject OsanaPhotos;

	public AudioSource Jukebox;

	public float Rotation;

	public float Speed;

	public float Timer;

	public int Phase;

	public GameObject RaibaruSchemeIcons;

	public GameObject SchemeIcons;

	public string[] RaibaruMethodNames;

	public string[] RaibaruMethodDescs;

	public string[] MethodNames;

	public string[] MethodDescs;

	public int[] RaibaruMethodDifficulties;

	public int[] MethodDifficulties;

	public Scheme[] RaibaruSchemeIDs;

	public Scheme[] SchemeIDs;

	public BooleanArray[] VideosToEnable;

	public Transform[] MonologueDestination;

	public AudioClip[] MonologueVoice;

	public AudioSource MyAudioSource;

	public string[] MonologueText;

	public int MonologuePhase;

	public UILabel Subtitle;

	public AudioClip[] FinalVoice;

	public int Frame;

	public UILabel Header;

	public UILabel MethodName;

	public UILabel MethodDesc;

	public Transform ScrollBar;

	public Transform IconPanel;

	public Transform RaibaruHighlight;

	public Transform Highlight;

	public Transform Reference;

	public GameObject[] Hearts;

	public bool NoChangeHeight;

	public bool Raibaru;

	public int RaibaruMethodID;

	public int TargetHeight;

	public int MethodID;

	public int Column;

	public int Row;

	public PostProcessingProfile Profile;

	private void Start()
	{
		Header.text = "How would you like to eliminate Raibaru?";
		ScrollBar.gameObject.SetActive(value: false);
		RaibaruSchemeIcons.SetActive(value: true);
		SchemeIcons.SetActive(value: false);
		CorkboardPhotos.SetActive(value: false);
		CorkboardLight.SetActive(value: false);
		OsanaPhotos.SetActive(value: false);
		Subtitle.text = "";
		if (!HomeGlobals.Night || GameGlobals.Eighties)
		{
			GameGlobals.CorkboardScene = true;
			base.gameObject.SetActive(value: false);
		}
		else if (!GameGlobals.CorkboardScene)
		{
			Video.transform.parent.localScale = Vector3.zero;
			base.transform.GetChild(0).gameObject.SetActive(value: true);
			CorkboardPhotos.SetActive(value: true);
			CorkboardLight.SetActive(value: true);
			OsanaPhotos.SetActive(value: true);
			SchemeSelectWindow.alpha = 0f;
			ExplanationPanel.alpha = 0f;
			Darkness.enabled = true;
			Darkness.alpha = 1f;
			Reticle.enabled = false;
			UpdateHighlight();
		}
		else
		{
			Debug.Log("Disabling the Corkboard cutscene because we've already seen it.");
			base.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (Frame == 10)
		{
			for (int i = 1; i < Videos.Length; i++)
			{
				Videos[i].enabled = false;
			}
		}
		Frame++;
		if (Phase < 3 && Input.GetButtonDown(InputNames.Xbox_X))
		{
			MonologuePhase = MonologueVoice.Length;
			base.transform.position = MonologueDestination[MonologuePhase - 1].position;
			base.transform.eulerAngles = new Vector3(0f, -180f, 0f);
			SkipPanel.alpha = 0f;
			Darkness.alpha = 0f;
			Jukebox.volume = 1f;
			Subtitle.text = "";
			Phase = 3;
		}
		if (Phase == 0)
		{
			Jukebox.volume = Mathf.MoveTowards(Jukebox.volume, 1f, Time.deltaTime);
			Darkness.alpha = Mathf.MoveTowards(Darkness.alpha, 0f, Time.deltaTime);
			if (Darkness.alpha == 0f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				Darkness.alpha = 0f;
				Jukebox.volume = 1f;
				Phase++;
			}
		}
		else if (Phase == 1)
		{
			Speed += Time.deltaTime * 0.1f;
			base.transform.position = Vector3.Lerp(base.transform.position, new Vector3(-0.9f, 1.5f, -1.5f), Time.deltaTime * Speed);
			Rotation = Mathf.Lerp(Rotation, -165f, Time.deltaTime * Speed);
			base.transform.eulerAngles = new Vector3(0f, Rotation, 0f);
			if (Speed > 1.2f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				base.transform.position = new Vector3(-0.9f, 1.5f, -1.5f);
				base.transform.eulerAngles = new Vector3(0f, -165f, 0f);
				Subtitle.text = MonologueText[MonologuePhase];
				MyAudioSource.clip = MonologueVoice[1];
				MyAudioSource.Play();
				UpdateVideos(MonologuePhase);
				Jukebox.volume = 0.5f;
				Rotation = -165f;
				Speed = 0f;
				Phase++;
			}
		}
		else if (Phase == 2)
		{
			Speed += Time.deltaTime * 2f;
			base.transform.position = Vector3.Lerp(base.transform.position, MonologueDestination[MonologuePhase].position, Time.deltaTime * Speed);
			Rotation = Mathf.Lerp(Rotation, -180f, Time.deltaTime * Speed);
			base.transform.eulerAngles = new Vector3(0f, Rotation, 0f);
			if (Input.GetButtonDown(InputNames.Xbox_A))
			{
				MonologuePhase++;
				if (MonologuePhase < MonologueVoice.Length)
				{
					MyAudioSource.clip = MonologueVoice[MonologuePhase];
					MyAudioSource.Play();
					Subtitle.text = MonologueText[MonologuePhase];
					UpdateVideos(MonologuePhase);
					Jukebox.volume = 0.5f;
					Speed = 0f;
				}
				else
				{
					SkipPanel.alpha = 0f;
					Subtitle.text = "";
					Phase++;
				}
			}
		}
		else if (Phase == 3)
		{
			SchemeSelectWindow.alpha = Mathf.MoveTowards(SchemeSelectWindow.alpha, 1f, Time.deltaTime);
			Jukebox.volume = Mathf.MoveTowards(Jukebox.volume, 1f, Time.deltaTime);
			if (SchemeSelectWindow.alpha == 1f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				SchemeSelectWindow.alpha = 1f;
				Jukebox.volume = 1f;
				Phase++;
			}
		}
		else if (Phase == 4)
		{
			ExplanationPanel.alpha = Mathf.MoveTowards(ExplanationPanel.alpha, 1f, Time.deltaTime);
			if (ExplanationPanel.alpha == 1f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				Video.enabled = true;
				ExplanationPanel.alpha = 1f;
				PromptBar.ClearButtons();
				PromptBar.Label[0].text = "Okay";
				PromptBar.UpdateButtons();
				PromptBar.Show = true;
				Phase++;
			}
		}
		else if (Phase == 5)
		{
			Video.transform.parent.localScale = Vector3.Lerp(Video.transform.parent.localScale, new Vector3(0.00075f, 0.00075f, 0f), Time.deltaTime * 10f);
			if (Input.GetButtonDown(InputNames.Xbox_A))
			{
				PromptBar.ClearButtons();
				PromptBar.Show = false;
				Phase++;
			}
		}
		else if (Phase == 6)
		{
			Video.transform.parent.localScale = Vector3.Lerp(Video.transform.parent.localScale, Vector3.zero, Time.deltaTime * 10f);
			ExplanationPanel.alpha = Mathf.MoveTowards(ExplanationPanel.alpha, 0f, Time.deltaTime);
			if (ExplanationPanel.alpha == 0f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				Video.transform.parent.localScale = Vector3.zero;
				Video.enabled = false;
				ExplanationPanel.alpha = 0f;
				PromptBar.ClearButtons();
				PromptBar.Label[0].text = "Choose";
				PromptBar.Label[4].text = "Select";
				PromptBar.Label[5].text = "Select";
				PromptBar.UpdateButtons();
				PromptBar.Show = true;
				Phase++;
			}
		}
		else if (Phase == 7)
		{
			if (InputManager.TappedRight)
			{
				Column++;
				if (Column > 3)
				{
					Column = 1;
				}
				UpdateHighlight();
			}
			if (InputManager.TappedLeft)
			{
				Column--;
				if (Column < 1)
				{
					Column = 3;
				}
				UpdateHighlight();
			}
			int num = 2;
			if (!Raibaru)
			{
				num = 7;
			}
			if (InputManager.TappedDown)
			{
				Row++;
				if (Row > num)
				{
					NoChangeHeight = true;
					TargetHeight = 0;
					Row = 1;
				}
				UpdateHighlight();
			}
			if (InputManager.TappedUp)
			{
				Row--;
				if (Row < 1)
				{
					NoChangeHeight = true;
					if (!Raibaru)
					{
						TargetHeight = 4;
					}
					Row = num;
				}
				UpdateHighlight();
			}
			if (Input.GetButtonDown(InputNames.Xbox_A))
			{
				if (Raibaru)
				{
					ScrollBar.gameObject.SetActive(value: true);
					RaibaruSchemeIcons.SetActive(value: false);
					SchemeIcons.SetActive(value: true);
					Header.text = "How would you like to eliminate Osana?";
					RaibaruMethodID = MethodID;
					Raibaru = false;
					Column = 1;
					Row = 1;
					UpdateHighlight();
				}
				else
				{
					PromptBar.Show = false;
					Phase++;
				}
			}
		}
		else if (Phase == 8)
		{
			SchemeSelectWindow.alpha = Mathf.MoveTowards(SchemeSelectWindow.alpha, 0f, Time.deltaTime);
			if (SchemeSelectWindow.alpha == 0f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				SchemeSelectWindow.alpha = 0f;
				if (RaibaruMethodID > 1 || MethodID > 1)
				{
					Subtitle.text = "The plan is set. Now all that remains is to execute it.";
					MyAudioSource.clip = FinalVoice[1];
				}
				else
				{
					Subtitle.text = "Eh...I'll just wing it.";
					MyAudioSource.clip = FinalVoice[2];
				}
				Jukebox.volume = 0.5f;
				MyAudioSource.Play();
				Phase++;
			}
		}
		else if (Phase == 9)
		{
			if (!MyAudioSource.isPlaying || Input.GetButtonDown(InputNames.Xbox_A))
			{
				Subtitle.text = "";
				Phase++;
			}
		}
		else if (Phase == 10)
		{
			Jukebox.volume = Mathf.MoveTowards(Jukebox.volume, 0f, Time.deltaTime * 0.5f);
			Darkness.alpha = Mathf.MoveTowards(Darkness.alpha, 1f, Time.deltaTime);
			if (Darkness.alpha == 1f || Input.GetButtonDown(InputNames.Xbox_A))
			{
				SchemeGlobals.SetSchemeUnlocked((int)RaibaruSchemeIDs[RaibaruMethodID], value: true);
				SchemeGlobals.SetSchemeStage((int)RaibaruSchemeIDs[RaibaruMethodID], 1);
				if (MethodID == 10)
				{
					SchemeGlobals.SetSchemeUnlocked(410, value: true);
					SchemeGlobals.SetSchemeUnlocked(408, value: true);
					SchemeGlobals.SetSchemeUnlocked(406, value: true);
					SchemeGlobals.SetSchemeUnlocked(407, value: true);
					SchemeGlobals.SetSchemeUnlocked(409, value: true);
					SchemeGlobals.SetSchemeStage(410, 1);
					SchemeGlobals.SetSchemeStage(408, 1);
					SchemeGlobals.SetSchemeStage(406, 1);
					SchemeGlobals.SetSchemeStage(407, 1);
					SchemeGlobals.SetSchemeStage(409, 1);
				}
				else if (MethodID == 19)
				{
					SchemeGlobals.SetSchemeUnlocked(401, value: true);
					SchemeGlobals.SetSchemeUnlocked(402, value: true);
					SchemeGlobals.SetSchemeUnlocked(403, value: true);
					SchemeGlobals.SetSchemeUnlocked(404, value: true);
					SchemeGlobals.SetSchemeUnlocked(405, value: true);
					SchemeGlobals.SetSchemeStage(401, 1);
					SchemeGlobals.SetSchemeStage(402, 1);
					SchemeGlobals.SetSchemeStage(403, 1);
					SchemeGlobals.SetSchemeStage(404, 1);
					SchemeGlobals.SetSchemeStage(405, 1);
				}
				else
				{
					SchemeGlobals.SetSchemeUnlocked((int)SchemeIDs[MethodID], value: true);
					SchemeGlobals.SetSchemeStage((int)SchemeIDs[MethodID], 1);
				}
				GameGlobals.CorkboardScene = true;
				Darkness.alpha = 1f;
				Jukebox.volume = 0f;
				HomeGlobals.Night = false;
				DateGlobals.Weekday = DayOfWeek.Sunday;
				if (DateGlobals.PassDays < 1)
				{
					DateGlobals.PassDays = 1;
				}
				SceneManager.LoadScene("CalendarScene");
			}
		}
		IconPanel.localPosition = Vector3.Lerp(IconPanel.localPosition, new Vector3(0f, 300 * TargetHeight, 0f), Time.deltaTime * 10f);
		ScrollBar.localPosition = Vector3.Lerp(ScrollBar.localPosition, new Vector3(-477.5f, 410f - (float)(Row - 1) * 136.66666f), Time.deltaTime * 10f);
		UpdateDOF(base.transform.position.z - CorkboardPhotos.transform.position.z);
	}

	public void UpdateHighlight()
	{
		GameObject[] hearts = Hearts;
		foreach (GameObject gameObject in hearts)
		{
			if (gameObject != null)
			{
				gameObject.GetComponent<UISprite>().alpha = 0.5f;
			}
		}
		MethodID = Column + (Row - 1) * 3;
		if (Raibaru)
		{
			RaibaruHighlight.localPosition = new Vector3(-600 + 300 * Column, 600 - 300 * Row, 0f);
			MethodName.text = RaibaruMethodNames[MethodID];
			MethodDesc.text = RaibaruMethodDescs[MethodID];
		}
		else
		{
			Highlight.localPosition = new Vector3(-600 + 300 * Column, 600 - 300 * Row, 0f);
			MethodName.text = MethodNames[MethodID];
			MethodDesc.text = MethodDescs[MethodID];
		}
		MethodDesc.text = MethodDesc.text.Replace("`", "\n\n");
		if (MethodID > 1)
		{
			int num = 0;
			for (num = ((!Raibaru) ? MethodDifficulties[MethodID] : RaibaruMethodDifficulties[MethodID]); num > 0; num--)
			{
				Hearts[num].GetComponent<UISprite>().alpha = 1f;
			}
		}
		if (NoChangeHeight)
		{
			NoChangeHeight = false;
		}
		else if (Highlight.position.y < Reference.position.y - 0.5f)
		{
			TargetHeight++;
		}
		else if (Highlight.position.y > Reference.position.y + 0.5f)
		{
			TargetHeight--;
		}
		TargetHeight = Mathf.Clamp(TargetHeight, 0, 4);
	}

	public void UpdateDOF(float Focus)
	{
		DepthOfFieldModel.Settings settings = Profile.depthOfField.settings;
		settings.focusDistance = Focus;
		Profile.depthOfField.settings = settings;
		UpdateAperture(5.6f);
	}

	public float GetDOF()
	{
		return Profile.depthOfField.settings.focusDistance;
	}

	public void UpdateAperture(float Aperture)
	{
		DepthOfFieldModel.Settings settings = Profile.depthOfField.settings;
		float num = (float)Screen.width / 1280f;
		settings.aperture = Aperture * num;
		settings.focalLength = 50f;
		Profile.depthOfField.settings = settings;
	}

	public void UpdateVideos(int phase)
	{
		for (int i = 1; i < Videos.Length; i++)
		{
			bool flag = i < VideosToEnable[phase].Boolean.Length && VideosToEnable[phase].Boolean[i];
			Videos[i].enabled = flag;
		}
	}
}

using UnityEngine;

public class SmokeBombScript : MonoBehaviour
{
	public StudentScript[] Students;

	public float TimeLimit = 15f;

	public float Timer;

	public bool BigStink;

	public bool Amnesia;

	public bool Stink;

	public int ID;

	private void Update()
	{
		Timer += Time.deltaTime;
		if (!(Timer > TimeLimit))
		{
			return;
		}
		if (!Stink)
		{
			StudentScript[] students = Students;
			foreach (StudentScript studentScript in students)
			{
				if (studentScript != null)
				{
					studentScript.Blind = false;
				}
			}
		}
		Object.Destroy(base.gameObject);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer != 9)
		{
			return;
		}
		StudentScript component = other.gameObject.GetComponent<StudentScript>();
		if (component != null)
		{
			if (Stink)
			{
				bool flag = false;
				if (component.InEvent && component.StudentManager.CookingEvent.Phase > 0)
				{
					Debug.Log("Student #" + component.StudentID + " was in Amai's Cooking Event when the stink bomb hit..");
					flag = true;
				}
				if (component != null && !component.Yandere.Noticed && !component.Guarding && !component.Fleeing)
				{
					Debug.Log("A student just entered a stink bomb cloud. Deciding what to do next.");
					if (component.Actions[component.Phase] == StudentActionType.ClubAction && component.Club == ClubType.Cooking && component.ClubActivityPhase > 0)
					{
						component.Subtitle.CustomText = "Ew, something stinks! I want to run from the smell, but I can't run while holding this tray...";
						component.Subtitle.UpdateLabel(SubtitleType.Custom, 0, 5f);
					}
					else if (component.InEvent && component.StinkBombSpecialCase == 0 && !flag)
					{
						Debug.Log("CookingEvent is: " + flag);
						Debug.Log("Student.InEvent is: " + component.InEvent);
						Debug.Log("Student.StinkBombSpecialCase is: " + component.StinkBombSpecialCase);
						component.Subtitle.CustomText = "Ew, something stinks! But, I want to finish what I'm doing...";
						component.Subtitle.UpdateLabel(SubtitleType.Custom, 0, 5f);
					}
					else
					{
						GoAway(component);
					}
				}
			}
			else
			{
				if (Amnesia && !component.Chasing)
				{
					component.ReturnToNormal();
				}
				Debug.Log(component.Name + " has been blinded.");
				Students[ID] = component;
				component.Blind = true;
				ID++;
			}
		}
		else
		{
			WitnessChanScript component2 = other.gameObject.GetComponent<WitnessChanScript>();
			if (component2 != null)
			{
				component2.Pathfinding.enabled = true;
				component2.Fleeing = true;
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (Stink)
		{
			if (other.gameObject.layer != 9)
			{
				return;
			}
			StudentScript component = other.gameObject.GetComponent<StudentScript>();
			bool flag = false;
			if (component.InEvent && component.StudentManager.CookingEvent.Phase > 0)
			{
				Debug.Log("Student #" + component.StudentID + " was in Amai's Cooking Event when the stink bomb hit..");
				flag = true;
			}
			if (component != null && !component.Yandere.Noticed && !component.Guarding && !component.Fleeing)
			{
				Debug.Log("A student just remained inside of a stink bomb cloud. Deciding what to do next.");
				if (component.Actions[component.Phase] == StudentActionType.ClubAction && component.Club == ClubType.Cooking && component.ClubActivityPhase > 0)
				{
					component.Subtitle.CustomText = "Ew, something stinks! I want to run from the smell, but I can't run while holding this tray...";
					component.Subtitle.UpdateLabel(SubtitleType.Custom, 0, 5f);
				}
				else if (component.InEvent && component.StinkBombSpecialCase == 0 && !flag)
				{
					component.Subtitle.CustomText = "Ew, something stinks! But, I want to finish what I'm doing...";
					component.Subtitle.UpdateLabel(SubtitleType.Custom, 0, 5f);
				}
				else if (!component.SmeltIt)
				{
					GoAway(component);
				}
			}
		}
		else if (Amnesia && other.gameObject.layer == 9)
		{
			StudentScript component2 = other.gameObject.GetComponent<StudentScript>();
			if (component2 != null && component2.Alarmed && !component2.Chasing)
			{
				component2.ReturnToNormal();
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!Stink && !Amnesia && other.gameObject.layer == 9)
		{
			StudentScript component = other.gameObject.GetComponent<StudentScript>();
			if (component != null)
			{
				Debug.Log(component.Name + " left a smoke cloud and stopped being blind.");
				component.Blind = false;
			}
		}
	}

	private void GoAway(StudentScript Student)
	{
		bool flag = false;
		if (Student.StudentID == 1 && Student.CurrentAction == StudentActionType.PrepareFoodForever)
		{
			flag = true;
		}
		if (!flag && !Student.Chasing && !Student.WitnessedMurder && !Student.WitnessedCorpse && !Student.Fleeing && !Student.Yandere.Noticed && !Student.Hunting && !Student.Confessing && !Student.Wet && !Student.Lethal && !Student.Emetic && !Student.Sedated && !Student.Headache && !Student.Vomiting && Student.ClubActivityPhase < 16 && !Student.EventSpecialCase && !Student.RetrievingMedicine)
		{
			Debug.Log(Student.Name + " just smelled a stink bomb!");
			if (Student.StudentManager.BakeSale.CurrentCustomer == Student)
			{
				Student.LeaveBakeSale();
			}
			Student.EmptyHands();
			Student.WasHurrying = Student.Hurry;
			if (Student.ReturningMisplacedWeapon)
			{
				Debug.Log("DropMisplacedWeapon() was called from this place in the code.");
				Student.DropMisplacedWeapon();
			}
			if (Student.BloodPool != null)
			{
				Debug.Log("ForgetAboutBloodPool() was called from this place in the code.");
				Student.ForgetAboutBloodPool();
			}
			if (Student.Investigating)
			{
				Student.StopInvestigating();
			}
			if (Student.Following)
			{
				Student.Yandere.Follower = null;
				Student.Yandere.Followers--;
				ParticleSystem.EmissionModule emission = Student.Hearts.emission;
				emission.enabled = false;
				Student.FollowCountdown.gameObject.SetActive(value: false);
				Student.Following = false;
			}
			if (Student.SolvingPuzzle)
			{
				Student.PuzzleTimer = 0f;
				Student.DropPuzzle();
			}
			if (Student.InEvent && Student.StinkBombSpecialCase > 0)
			{
				Debug.Log("Hit a student who was in an event with a stink bomb special case.");
				Student.Subtitle.CustomText = "Ew! Something STINKS! Gonna hold my breath until it's gone...";
				Student.Subtitle.UpdateLabel(SubtitleType.Custom, 0, 5f);
				Student.CharacterAnimation.CrossFade("f02_stinkBombReact_00");
				Student.Pathfinding.canSearch = false;
				Student.Pathfinding.canMove = false;
				Student.Ragdoll.Zs.SetActive(value: false);
				Student.StinkBombSpecialCase = 2;
			}
			else
			{
				Student.CurrentDestination = Student.StudentManager.GoAwaySpots.List[Student.StudentID];
				Student.Pathfinding.target = Student.StudentManager.GoAwaySpots.List[Student.StudentID];
				Student.Pathfinding.canSearch = true;
				Student.Pathfinding.canMove = true;
				Student.CharacterAnimation.CrossFade(Student.SprintAnim);
				Student.DistanceToDestination = 100f;
				Student.Pathfinding.speed = 4f;
				Student.AmnesiaTimer = 10f;
				Student.HadAmnesia = true;
				Student.GoAway = true;
			}
			Student.FocusOnStudent = false;
			Student.FocusOnYandere = false;
			Student.Distracted = true;
			Student.Drownable = false;
			Student.Pushable = false;
			Student.Alarmed = false;
			Student.Routine = false;
			if (BigStink)
			{
				Student.GoAwayLimit = 60f;
			}
			if (Stink)
			{
				Student.OriginalSprintAnim = Student.SprintAnim;
				Student.SprintAnim = Student.GenderPrefix + "runStink_00";
				Debug.Log(Student.name + "'s OriginalSprintAnim is: " + Student.OriginalSprintAnim);
				Debug.Log(Student.name + "'s SprintAnim is: " + Student.SprintAnim);
				Student.SmeltIt = true;
			}
			Student.AlarmTimer = 0f;
			if (Student.Nemesis)
			{
				Student.gameObject.GetComponent<NemesisScript>().Aggressive = true;
				Student.CurrentDestination = Student.Yandere.transform;
				Student.Pathfinding.target = Student.Yandere.transform;
			}
		}
	}
}

using System;
using System.IO;
using UnityEngine;

public class EightiesClubDialogueScript : MonoBehaviour
{
	public SubtitleScript Subtitle;

	public string[] fileNames;

	public string folderPath = "CustomMode/ClubLeaders/";

	public AudioClip[] AmaiLines;

	public AudioClip[] ShoveClips;

	public AudioClip[] ChaseClips;

	public AudioClip[] SprayClips;

	public AudioClip[] BreakUpClips;

	public AudioClip[] CouncilCorpseClips;

	public AudioClip[] CouncilCounselorClips;

	public AudioClip[] CouncilNoticeClips;

	public AudioClip[] HmmClips;

	public AudioClip[] StrictReportClips;

	public AudioClip[] CasualReportClips;

	public AudioClip[] GraceReportClips;

	public AudioClip[] EdgyReportClips;

	public void UpdateEightiesDialogue(int ClubID)
	{
		if (!GameGlobals.CustomMode)
		{
			switch (ClubID)
			{
			case 2:
				Subtitle.ClubGreetings[ClubID] = "Oh my, you must be a fan! Sorry, I'm not signing autographs right now...";
				Subtitle.Club2Info[1] = "We are Akademi's Drama Club - rising stars, the next generation of talent, the future of the entertainment industry!";
				Subtitle.Club2Info[2] = "You are welcome to join us, if you'd like to! Come on, don't you want to be able to say that you knew us before we were famous?";
				Subtitle.Club2Info[3] = "Plus, if you join our club, you'll get access to our equipment! Just don't do anything naughty while wearing our masks and gloves!";
				Subtitle.ClubUnwelcomes[ClubID] = "You can't just put on a performance and expect me to forget what you did! You MURDERED someone. I SAW it. Now, leave!";
				Subtitle.ClubKicks[ClubID] = "One of my crewmates wants you gone, so I'm going to have to cut you from our crew. Sorry, kid...that's showbiz.";
				Subtitle.ClubJoins[ClubID] = "So, you wish to join our exclusive entourage?";
				Subtitle.ClubAccepts[ClubID] = "Normally, I'd make you audition for the role...but I can already see your star quality! You've got the part!";
				Subtitle.ClubRefuses[ClubID] = "Ah, tsk tsk. Well, I understand...not everyone is cut out to be a celebrity, after all.";
				Subtitle.ClubRejoins[ClubID] = "I already gave you a shot at stardom, and you blew it. You left our crew, and THE SHOW MUST GO ON...without you.";
				Subtitle.ClubExclusives[ClubID] = "If you want to prove that you're ready to commit to the performing arts, you'll have to drop your current club.";
				Subtitle.ClubGrudges[ClubID] = "Sorry, I can't let you join us. One of my crewmates...isn't your biggest fan. Please leave before you cause a scandal!";
				Subtitle.ClubQuits[ClubID] = "What's this? You wish to leave our crew?";
				Subtitle.ClubConfirms[ClubID] = "How unprofessional of you! I didn't even have enough time to prepare an understudy...";
				Subtitle.ClubDenies[ClubID] = "Good decision! The road to stardom is tough, but it'll all be worth it!";
				Subtitle.ClubFarewells[ClubID] = "Remember my name, kid!";
				Subtitle.ClubActivities[ClubID] = "You're needed on set! Please, get into position!";
				Subtitle.ClubEarlies[ClubID] = "We'll be rehearsing between 5:00 and 5:30. I hope to see you on set!";
				Subtitle.ClubLates[ClubID] = "Sorry, kid. Your call time was between 5:00 and 5:30, and you've missed it.";
				Subtitle.ClubYeses[ClubID] = "Three...two...one...aaaaand, ACTION!";
				Subtitle.ClubNoes[ClubID] = "My, what a diva. Fine, I'll pause production, but only until 5:30.";
				break;
			case 3:
				Subtitle.ClubGreetings[ClubID] = "...uh...is there...something wrong...?...";
				Subtitle.Club3Info[1] = "We are the Occult Club. We study the supernatural...with a particular emphasis on black magic and demons.";
				Subtitle.Club3Info[2] = "Please, don't get the wrong idea...we don't wish harm on anyone, we're just fascinated by anything...otherworldly.";
				Subtitle.Club3Info[3] = "If you join our club, you'll grow a tolerance for...horrific things. In short...you'll develop a stronger grip on your sanity.";
				Subtitle.ClubUnwelcomes[ClubID] = "You! Do you think that just because I enjoy the Occult, I would condone murder?! Begone...or I'll cast a hex on you!";
				Subtitle.ClubKicks[ClubID] = "I apologize, but...your dark aura is interfering with our rituals. You simply...can't be in this club anymore.";
				Subtitle.ClubJoins[ClubID] = "Wait...what? You...really want to join us? You're...not pulling a prank on me, are you?";
				Subtitle.ClubAccepts[ClubID] = "Oh, joyous day! Thank you...for being open minded.";
				Subtitle.ClubRefuses[ClubID] = "Oh. Yes...I should have known. Run along, now...before someone sees you talking to us ''freaks''...";
				Subtitle.ClubRejoins[ClubID] = "Honestly...it hurt when you left us. We couldn't bear to go through that again. So, no...you can't come back.";
				Subtitle.ClubExclusives[ClubID] = "I can tell that you're just pretending to be interested in joining our club; you're already a member of another club.";
				Subtitle.ClubGrudges[ClubID] = "One of my clubmembers is certain that you are possessed by a demon. For our safety...I can't let you join our club..";
				Subtitle.ClubQuits[ClubID] = "Oh, no...don't tell me you're...quitting...?";
				Subtitle.ClubConfirms[ClubID] = "Ugh...I should have known...I thought you would be different, but...no...in the end...you're just like everyone else.";
				Subtitle.ClubDenies[ClubID] = "Phew...that's a relief. You really had me worried there!";
				Subtitle.ClubFarewells[ClubID] = "...uh...goodbye...I guess...";
				Subtitle.ClubActivities[ClubID] = "The stars have aligned. The time is right for a ritual. You will be joining us, yes?";
				Subtitle.ClubEarlies[ClubID] = "The door to the spirit realm will open between 5:00 and 5:30. Please join us then for a ritual.";
				Subtitle.ClubLates[ClubID] = "Sorry, you're too late. The door to the spirit realm closed at 5:30. ...I hope that you didn't skip the ritual on purpose...";
				Subtitle.ClubYeses[ClubID] = "Excellent! Let us begin the incantation...";
				Subtitle.ClubNoes[ClubID] = "Please hurry...we can't begin the ritual after 5:30.";
				break;
			case 4:
				Subtitle.ClubGreetings[ClubID] = "A friend! Bienvenue!";
				Subtitle.Club4Info[1] = "We are the Art Club of Akademi! We specialize in all forms of visual artistry. Painting, drawing, sculpting, and crafting, to name a few!";
				Subtitle.Club4Info[2] = "As an experienced artiste, I'd be happy to make you my protege. Before you know it, you'll be creating your very own masterpieces!";
				Subtitle.Club4Info[3] = "If you intend to get messy, wear one of our smocks! Then nobody will bat an eyelash at anything you've spilled on yourself! C'est bon!";
				Subtitle.ClubUnwelcomes[ClubID] = "You think you can come in here and put on an innocent facade? Au contraire! I saw what you did, now get out of my sight!";
				Subtitle.ClubKicks[ClubID] = "I'm sorry, but I don't think you're a good fit for our club. You're going to have to leave. Hasta la vista!";
				Subtitle.ClubJoins[ClubID] = "Would you like to join moi and my fellow artistes?";
				Subtitle.ClubAccepts[ClubID] = "C'est magnifique! Welcome to the art club!";
				Subtitle.ClubRefuses[ClubID] = "In that case, please leave me to tend to mon art.";
				Subtitle.ClubRejoins[ClubID] = "Well, well - I seem to have a case of deja vu! Sorry, but I can't let you rejoin the club after you've already quit once before.";
				Subtitle.ClubExclusives[ClubID] = "Non; you're already in a club. If you want to join us, you'll have to quit your current club.";
				Subtitle.ClubGrudges[ClubID] = "I'm sorry, but it seems you've made a faux pas in front of one of my members, it's best you don't join the club.";
				Subtitle.ClubQuits[ClubID] = "Pardon, but are you really considering leaving the club?";
				Subtitle.ClubConfirms[ClubID] = "What a shame...oh, well. C'est la vie!";
				Subtitle.ClubDenies[ClubID] = "Oui, I'm happy to hear that!";
				Subtitle.ClubFarewells[ClubID] = "Au revoir!";
				Subtitle.ClubActivities[ClubID] = "Shall we begin our club rendezvous?";
				Subtitle.ClubEarlies[ClubID] = "I'm glad that you feel inspired! But, it's not time for our club activity yet. We will create artwork en masse from 5:00 to 5:30.";
				Subtitle.ClubLates[ClubID] = "Non, it's too late to join. We've already washed our brushes! Next time, make sure you're here between 5:00 and 5:30.";
				Subtitle.ClubYeses[ClubID] = "Bien, bien! Let's begin!";
				Subtitle.ClubNoes[ClubID] = "Take your time to find your muse, mon cheri. But, we can't wait past 5:30.";
				break;
			}
		}
		else
		{
			LoadClubLeaderSubtitles();
			LoadClubInfo();
		}
	}

	public void UpdateDialogue(int ClubID)
	{
		if (ClubID == 1)
		{
			Subtitle.ClubGreetings[ClubID] = "Oh, hello there! Did you want to talk to me about the Cooking Club?";
			Subtitle.Club1Info[1] = "Well, like our name suggests, everyone in this club loves to prepare food! And all of us share a common desire to make people smile by serving them delicious treats!";
			Subtitle.Club1Info[2] = "You'll find a wide range of appetites here! Some of us are health nuts who prioritize nutrition, while others have a sweet tooth and want to eat dessert for every meal, haha!";
			Subtitle.Club1Info[3] = "If you join our club, you'll have access to all of our tasty ingredients, and you'll be able to make meals for others! Serving someone a yummy snack is a great way to make friends fast, you know!";
			Subtitle.ClubJoins[ClubID] = "Oh! Are you interested in joining our club?";
			Subtitle.ClubAccepts[ClubID] = "Oh, that's wonderful! Welcome to the club! I hope you enjoy your time with us!";
			Subtitle.ClubRefuses[ClubID] = "Aww, that's okay, I understand! Choosing a club is a big decision, after all. If you ever change your mind, we'll be right here!";
			Subtitle.ClubExclusives[ClubID] = "Oh, gosh! Um, I know this isn't what you'd like to hear, but you can't be a member of two clubs at the same time. If you want to join us, you'd have to quit your current club. I'm sorry about that!";
			Subtitle.ClubQuits[ClubID] = "Uh-oh...is something wrong? Do you need to...leave our club?";
			Subtitle.ClubConfirms[ClubID] = "Oh, no...is that really how you feel? I'm so sorry to hear that...but...I understand. I'm sad to see you go, but I wish you the best of luck in the future!";
			Subtitle.ClubDenies[ClubID] = "Phew! For a second there, I was afraid you were about to leave us! I'm so glad you're going to stay!";
			Subtitle.ClubEarlies[ClubID] = "We're all going to get together between 5:00 and 5:30 to prepare a yummy meal! I really hope that we'll see you there!";
			Subtitle.ClubLates[ClubID] = "Oh, dear...I'm so sorry! We already finished the meal that we were preparing! Um, next time, please try to join us before 5:30, okay...?";
			Subtitle.ClubActivities[ClubID] = "It's so good to see you! We're about to begin cooking a meal! Would you like to join us?";
			Subtitle.ClubYeses[ClubID] = "Yay! Let's get started right away!";
			Subtitle.ClubNoes[ClubID] = "Oh! Um, okay! We'll wait for you, but...we can't wait any longer than 5:30, alright...?";
			Subtitle.ClubRejoins[ClubID] = "Um...I'm sorry...it's kinda hard to consider letting you join the club again...we only want people in the club if they're going to take it seriously, and...you didn't seem very serious about it last time...sorry...";
			Subtitle.ClubKicks[ClubID] = "Uhhhhh...it's...not really easy to find the right words to say this...but...well...you're just...not a good fit for our club...and...I have to ask you to leave...I'm sorry...please don't take offense...";
			Subtitle.ClubUnwelcomes[ClubID] = "Y...you...killed someone! Are you just...trying to pretend that it didn't happen?! I...I saw it! I...saw...it! I can't just...forget that! Look...I don't want to make a scene, so please...leave. Just...leave.";
			Subtitle.ClubGrudges[ClubID] = "Oh, gosh...this is...really awkward...um...okay, so...one of my clubmates...well...I'm sorry, but, they have a big problem with you, so...I...just can't let you join the club. I'm sorry...I'm very sorry!";
			Subtitle.ClubFarewells[ClubID] = "Bye bye for now! Hope to see you later!";
			Subtitle.ClubExplainKicks[ClubID] = "Oh, I'm sorry...You never showed up for club activities, so...I assumed you didn't want to be part of the club anymore. I...already took you off the club's member list. You're...not a member of the club anymore. Please don't take it personally...";
			Subtitle.ClubGreetingClips[ClubID] = AmaiLines[0];
			Subtitle.Club1Clips[1] = AmaiLines[1];
			Subtitle.Club1Clips[2] = AmaiLines[2];
			Subtitle.Club1Clips[3] = AmaiLines[3];
			Subtitle.ClubJoinClips[ClubID] = AmaiLines[4];
			Subtitle.ClubAcceptClips[ClubID] = AmaiLines[5];
			Subtitle.ClubRefuseClips[ClubID] = AmaiLines[6];
			Subtitle.ClubExclusiveClips[ClubID] = AmaiLines[7];
			Subtitle.ClubQuitClips[ClubID] = AmaiLines[8];
			Subtitle.ClubConfirmClips[ClubID] = AmaiLines[9];
			Subtitle.ClubDenyClips[ClubID] = AmaiLines[10];
			Subtitle.ClubEarlyClips[ClubID] = AmaiLines[11];
			Subtitle.ClubLateClips[ClubID] = AmaiLines[12];
			Subtitle.ClubActivityClips[ClubID] = AmaiLines[13];
			Subtitle.ClubYesClips[ClubID] = AmaiLines[14];
			Subtitle.ClubNoClips[ClubID] = AmaiLines[15];
			Subtitle.ClubRejoinClips[ClubID] = AmaiLines[16];
			Subtitle.ClubKickClips[ClubID] = AmaiLines[17];
			Subtitle.ClubUnwelcomeClips[ClubID] = AmaiLines[18];
			Subtitle.ClubGrudgeClips[ClubID] = AmaiLines[19];
			Subtitle.ClubFarewellClips[ClubID] = AmaiLines[20];
			Subtitle.ClubExplainKickClips[ClubID] = AmaiLines[21];
		}
	}

	private void LoadClubLeaderSubtitles()
	{
		string path = Path.Combine(Application.streamingAssetsPath, folderPath);
		for (int i = 1; i < fileNames.Length; i++)
		{
			string path2 = fileNames[i] + ".txt";
			string text = Path.Combine(path, path2);
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				foreach (string text2 in array)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string[] array2 = text2.Split(new string[1] { ": " }, StringSplitOptions.RemoveEmptyEntries);
						if (array2.Length >= 2)
						{
							string key = array2[0].Trim();
							string value = array2[1].Trim();
							AssignToSubtitleVariable(i, key, value);
						}
					}
				}
			}
			else
			{
				Debug.LogError("File not found: " + text);
			}
		}
	}

	private void AssignToSubtitleVariable(int clubID, string key, string value)
	{
		switch (key)
		{
		case "Greeting":
			Subtitle.ClubGreetings[clubID] = value;
			break;
		case "Unwelcome":
			Subtitle.ClubUnwelcomes[clubID] = value;
			break;
		case "Kick":
			Subtitle.ClubKicks[clubID] = value;
			break;
		case "Join":
			Subtitle.ClubJoins[clubID] = value;
			break;
		case "Accept":
			Subtitle.ClubAccepts[clubID] = value;
			break;
		case "Refuse":
			Subtitle.ClubRefuses[clubID] = value;
			break;
		case "Rejoin":
			Subtitle.ClubRejoins[clubID] = value;
			break;
		case "Exclusive":
			Subtitle.ClubExclusives[clubID] = value;
			break;
		case "Grudge":
			Subtitle.ClubGrudges[clubID] = value;
			break;
		case "Quit":
			Subtitle.ClubQuits[clubID] = value;
			break;
		case "Confirm":
			Subtitle.ClubConfirms[clubID] = value;
			break;
		case "Deny":
			Subtitle.ClubDenies[clubID] = value;
			break;
		case "Farewell":
			Subtitle.ClubFarewells[clubID] = value;
			break;
		case "Activity":
			Subtitle.ClubActivities[clubID] = value;
			break;
		case "Early":
			Subtitle.ClubEarlies[clubID] = value;
			break;
		case "Late":
			Subtitle.ClubLates[clubID] = value;
			break;
		case "Yes":
			Subtitle.ClubYeses[clubID] = value;
			break;
		case "No":
			Subtitle.ClubNoes[clubID] = value;
			break;
		case "KickExplanation":
			Subtitle.ClubExplainKicks[clubID] = value;
			break;
		default:
			Debug.LogWarning($"Unknown key: {key} in file for ClubID {clubID}");
			break;
		}
	}

	private void LoadClubInfo()
	{
		string path = Path.Combine(Application.streamingAssetsPath, folderPath);
		for (int i = 1; i < fileNames.Length; i++)
		{
			string path2 = fileNames[i] + ".txt";
			string text = Path.Combine(path, path2);
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text);
				string[] array2 = new string[3];
				string[] array3 = array;
				foreach (string text2 in array3)
				{
					if (string.IsNullOrWhiteSpace(text2))
					{
						continue;
					}
					string[] array4 = text2.Split(new string[1] { ": " }, StringSplitOptions.RemoveEmptyEntries);
					if (array4.Length >= 2)
					{
						string text3 = array4[0].Trim();
						string text4 = array4[1].Trim();
						switch (text3)
						{
						case "Info1":
							array2[0] = text4;
							break;
						case "Info2":
							array2[1] = text4;
							break;
						case "Info3":
							array2[2] = text4;
							break;
						}
					}
				}
				AssignToClubInfoVariable(i, array2);
			}
			else
			{
				Debug.LogError("File not found: " + text);
			}
		}
	}

	private void AssignToClubInfoVariable(int clubID, string[] clubInfo)
	{
		switch (clubID)
		{
		case 1:
			Subtitle.Club1Info[1] = clubInfo[0];
			Subtitle.Club1Info[2] = clubInfo[1];
			Subtitle.Club1Info[3] = clubInfo[2];
			break;
		case 2:
			Subtitle.Club2Info[1] = clubInfo[0];
			Subtitle.Club2Info[2] = clubInfo[1];
			Subtitle.Club2Info[3] = clubInfo[2];
			break;
		case 3:
			Subtitle.Club3Info[1] = clubInfo[0];
			Subtitle.Club3Info[2] = clubInfo[1];
			Subtitle.Club3Info[3] = clubInfo[2];
			break;
		case 4:
			Subtitle.Club4Info[1] = clubInfo[0];
			Subtitle.Club4Info[2] = clubInfo[1];
			Subtitle.Club4Info[3] = clubInfo[2];
			break;
		case 5:
			Subtitle.Club5Info[1] = clubInfo[0];
			Subtitle.Club5Info[2] = clubInfo[1];
			Subtitle.Club5Info[3] = clubInfo[2];
			break;
		case 6:
			Subtitle.Club6Info[1] = clubInfo[0];
			Subtitle.Club6Info[2] = clubInfo[1];
			Subtitle.Club6Info[3] = clubInfo[2];
			break;
		case 7:
			Subtitle.Club7InfoLight[1] = clubInfo[0];
			Subtitle.Club7InfoLight[2] = clubInfo[1];
			Subtitle.Club7InfoLight[3] = clubInfo[2];
			Subtitle.Club7InfoDark[1] = clubInfo[0];
			Subtitle.Club7InfoDark[2] = clubInfo[1];
			Subtitle.Club7InfoDark[3] = clubInfo[2];
			break;
		case 8:
			Subtitle.Club8Info[1] = clubInfo[0];
			Subtitle.Club8Info[2] = clubInfo[1];
			Subtitle.Club8Info[3] = clubInfo[2];
			break;
		case 9:
			Subtitle.Club9Info[1] = clubInfo[0];
			Subtitle.Club9Info[2] = clubInfo[1];
			Subtitle.Club9Info[3] = clubInfo[2];
			break;
		case 10:
			Subtitle.Club10Info[1] = clubInfo[0];
			Subtitle.Club10Info[2] = clubInfo[1];
			Subtitle.Club10Info[3] = clubInfo[2];
			break;
		case 11:
			Subtitle.Club11Info[1] = clubInfo[0];
			Subtitle.Club11Info[2] = clubInfo[1];
			Subtitle.Club11Info[3] = clubInfo[2];
			break;
		case 12:
			Subtitle.Club12Info[1] = clubInfo[0];
			Subtitle.Club12Info[2] = clubInfo[1];
			Subtitle.Club12Info[3] = clubInfo[2];
			break;
		case 13:
			Subtitle.Club13Info[1] = clubInfo[0];
			Subtitle.Club13Info[2] = clubInfo[1];
			Subtitle.Club13Info[3] = clubInfo[2];
			break;
		}
	}
}

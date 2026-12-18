using System;
using System.Threading;
using Unity;
using UnityEngine;

public class TField : IActionListener
{
	public bool isFocus;

	public int x;

	public int y;

	public int width;

	public int height;

	public bool lockArrow;

	public bool justReturnFromTextBox;

	public bool paintFocus = true;

	public const sbyte KEY_LEFT = 14;

	public const sbyte KEY_RIGHT = 15;

	public const sbyte KEY_CLEAR = 19;

	public static int typeXpeed = 2;

	private static readonly int[] MAX_TIME_TO_CONFIRM_KEY = new int[7] { 30, 14, 11, 9, 6, 4, 2 };

	private static int CARET_HEIGHT = 0;

	private static readonly int CARET_WIDTH = 1;

	private static readonly int CARET_SHOWING_TIME = 5;

	private static readonly int TEXT_GAP_X = 4;

	private static readonly int MAX_SHOW_CARET_COUNER = 10;

	public static readonly int INPUT_TYPE_ANY = 0;

	public static readonly int INPUT_TYPE_NUMERIC = 1;

	public static readonly int INPUT_TYPE_PASSWORD = 2;

	public static readonly int INPUT_ALPHA_NUMBER_ONLY = 3;

	private static string[] print = new string[12]
	{
		" 0", ".,@?!_1\"/$-():*+<=>;%&~#%^&*{}[];'/1", "abc2áàảãạâấầẩẫậăắằẳẵặ2", "def3đéèẻẽẹêếềểễệ3", "ghi4íìỉĩị4", "jkl5", "mno6óòỏõọôốồổỗộơớờởỡợ6", "pqrs7", "tuv8úùủũụưứừửữự8", "wxyz9ýỳỷỹỵ9",
		"*", "#"
	};

	private static string[] printA = new string[12]
	{
		"0", "1", "abc2", "def3", "ghi4", "jkl5", "mno6", "pqrs7", "tuv8", "wxyz9",
		"0", "0"
	};

	private static string[] printBB = new string[17]
	{
		" 0", "er1", "ty2", "ui3", "df4", "gh5", "jk6", "cv7", "bn8", "m9",
		"0", "0", "qw!", "as?", "zx", "op.", "l,"
	};

	private string text = string.Empty;

	private string passwordText = string.Empty;

	private string paintedText = string.Empty;

	private int caretPos;

	private int counter;

	private int maxTextLenght = 500;

	private int offsetX;

	private static int lastKey = -1984;

	private int keyInActiveState;

	private int indexOfActiveChar;

	private int showCaretCounter = MAX_SHOW_CARET_COUNER;

	private int inputType = INPUT_TYPE_ANY;

	public static bool isQwerty = true;

	public static int typingModeAreaWidth;

	public static int mode = 0;

	public static long timeChangeMode;

	public static readonly string[] modeNotify = new string[4] { "abc", "Abc", "ABC", "123" };

	public static readonly int NOKIA = 0;

	public static readonly int MOTO = 1;

	public static readonly int ORTHER = 2;

	public static readonly int BB = 3;

	public static int changeModeKey = 11;

	public static readonly sbyte abc = 0;

	public static readonly sbyte Abc = 1;

	public static readonly sbyte ABC = 2;

	public static readonly sbyte number123 = 3;

	public static TField currentTField;

	public bool isTfield;

	public bool isPaintMouse = true;

	public string name = string.Empty;

	public string title = string.Empty;

	public string strInfo;

	public Command cmdClear;

	public Command cmdDoneAction;

	private mScreen parentScr;

	private int timeDelayKyCode;

	private int holdCount;

	public static int changeDau;

	private int indexDau = -1;

	private int indexTemplate;

	private int indexCong;

	private long timeDau;

	private static string printDau = "aáàảãạâấầẩẫậăắằẳẵặeéèẻẽẹêếềểễệiíìỉĩịoóòỏõọôốồổỗộơớờởỡợuúùủũụưứừửữựyýỳỷỹỵ";

	public static Image imgTf;

	public int timePutKeyClearAll;

	public int timeClearFirt;

	public bool isPaintCarret;

	public bool showSubTextField = true;

	public static TouchScreenKeyboard kb;

	public static int[][] BBKEY = new int[17][]
	{
		new int[2] { 32, 48 },
		new int[2] { 49, 69 },
		new int[2] { 50, 84 },
		new int[2] { 51, 85 },
		new int[2] { 52, 68 },
		new int[2] { 53, 71 },
		new int[2] { 54, 74 },
		new int[2] { 55, 67 },
		new int[2] { 56, 66 },
		new int[2] { 57, 77 },
		new int[2] { 42, 128 },
		new int[2] { 35, 137 },
		new int[2] { 33, 113 },
		new int[2] { 63, 97 },
		new int[3] { 64, 121, 122 },
		new int[2] { 46, 111 },
		new int[2] { 44, 108 }
	};

	public TField(mScreen parentScr)
	{
		text = string.Empty;
		this.parentScr = parentScr;
		init();
	}

	public TField()
	{
		text = string.Empty;
		init();
	}

	public TField(int x, int y, int w, int h)
	{
		text = string.Empty;
		init();
		this.x = x;
		this.y = y;
		width = w;
		height = h;
	}

	public TField(string text, int maxLen, int inputType)
	{
		this.text = text;
		maxTextLenght = maxLen;
		this.inputType = inputType;
		init();
		isTfield = true;
	}

	public static bool setNormal(char ch)
	{
		if ((ch < '0' || ch > '9') && (ch < 'A' || ch > 'Z') && (ch < 'a' || ch > 'z'))
		{
			return false;
		}
		return true;
	}

	public void doChangeToTextBox()
	{
	}

	public static void setVendorTypeMode(int mode)
	{
		if (mode == MOTO)
		{
			print[0] = "0";
			print[10] = " *";
			print[11] = "#";
			changeModeKey = 35;
		}
		else if (mode == NOKIA)
		{
			print[0] = " 0";
			print[10] = "*";
			print[11] = "#";
			changeModeKey = 35;
		}
		else if (mode == ORTHER)
		{
			print[0] = "0";
			print[10] = "*";
			print[11] = " #";
			changeModeKey = 42;
		}
	}

	public void init()
	{
		CARET_HEIGHT = mScreen.ITEM_HEIGHT + 1;
		cmdClear = new Command(mResources.DELETE, this, 1000, null);
		if (Main.isPC)
		{
			typeXpeed = 0;
		}
		if (imgTf == null)
		{
			imgTf = GameCanvas.loadImage("/mainImage/myTexture2dtf.png");
		}
	}

	public void clearKeyWhenPutText(int keyCode)
	{
		if (keyCode == -8 && timeDelayKyCode <= 0)
		{
			if (timeDelayKyCode <= 0)
			{
				timeDelayKyCode = 1;
			}
			clear();
		}
	}

	public void clearAllText()
	{
		text = string.Empty;
		if (kb != null)
		{
			kb.text = string.Empty;
		}
		caretPos = 0;
		setOffset(0);
		setPasswordTest();
	}

	public void clear()
	{
		if (caretPos > 0 && text.Length > 0)
		{
			text = text.Substring(0, caretPos - 1) + text.Substring(caretPos);
			caretPos--;
			setOffset(0);
			setPasswordTest();
			if (kb != null)
			{
				kb.text = text;
			}
		}
	}

	public void backspaceImmediate()
	{
		clear();
	}

	public void moveCaretLeft()
	{
		if (caretPos > 0)
		{
			caretPos--;
			setOffset(0);
			showCaretCounter = MAX_SHOW_CARET_COUNER;
		}
	}

	public void moveCaretRight()
	{
		if (caretPos < text.Length)
		{
			caretPos++;
			setOffset(0);
			showCaretCounter = MAX_SHOW_CARET_COUNER;
		}
	}

	public void pasteText(string clip)
	{
		if (string.IsNullOrEmpty(clip)) return;
		string clean = clip.Replace("\r", string.Empty).Replace("\n", " ");
		for (int i = 0; i < clean.Length; i++)
		{
			char ch = clean[i];
			if (ch >= 32 && ch != 127)
			{
				inputUnicodeChar(ch, useTelex: false);
			}
		}
	}

	private static readonly string[] VN_VOWEL_TABLE = new string[12]
	{
		"aáàảãạ",
		"ăắằẳẵặ",
		"âấầẩẫậ",
		"eéèẻẽẹ",
		"êếềểễệ",
		"iíìỉĩị",
		"oóòỏõọ",
		"ôốồổỗộ",
		"ơớờởỡợ",
		"uúùủũụ",
		"ưứừửữự",
		"yýỳỷỹỵ"
	};

	private static bool FindVnVowel(char c, out int row, out int tone, out bool isUpper)
	{
		isUpper = char.IsUpper(c);
		char lower = char.ToLower(c);
		for (int r = 0; r < VN_VOWEL_TABLE.Length; r++)
		{
			int idx = VN_VOWEL_TABLE[r].IndexOf(lower);
			if (idx >= 0)
			{
				row = r;
				tone = idx;
				return true;
			}
		}
		row = -1;
		tone = 0;
		return false;
	}

	private static char MakeVnVowel(int row, int tone, bool isUpper)
	{
		char res = VN_VOWEL_TABLE[row][tone];
		return isUpper ? char.ToUpper(res) : res;
	}

	private static bool IsVnVowel(char c)
	{
		return FindVnVowel(c, out _, out _, out _);
	}

	private static bool IsValidVnOnset(string onsetLower)
	{
		switch (onsetLower)
		{
		case "":
		case "b":
		case "c":
		case "ch":
		case "d":
		case "đ":
		case "g":
		case "gh":
		case "gi":
		case "h":
		case "k":
		case "kh":
		case "l":
		case "m":
		case "n":
		case "ng":
		case "ngh":
		case "nh":
		case "p":
		case "ph":
		case "qu":
		case "r":
		case "s":
		case "t":
		case "th":
		case "tr":
		case "v":
		case "x":
			return true;
		default:
			return false;
		}
	}

	private static bool IsValidVnCoda(string codaLower)
	{
		switch (codaLower)
		{
		case "":
		case "c":
		case "ch":
		case "m":
		case "n":
		case "ng":
		case "nh":
		case "p":
		case "t":
			return true;
		default:
			return false;
		}
	}

	private static bool ParseVnSyllable(string word, out string onsetLower, out int vStart, out int vEnd, out string codaLower)
	{
		onsetLower = string.Empty;
		vStart = -1;
		vEnd = -1;
		codaLower = string.Empty;
		if (string.IsNullOrEmpty(word)) return false;

		int firstVowel = -1;
		for (int i = 0; i < word.Length; i++)
		{
			if (IsVnVowel(word[i]))
			{
				firstVowel = i;
				break;
			}
		}
		if (firstVowel < 0) return false;

		// Handle "qu" onset when another vowel follows u (e.g., qua, quy, quoc)
		if (firstVowel == 1 && char.ToLower(word[0]) == 'q' && FindVnVowel(word[1], out int qRow, out _, out _) && (qRow == 9 || qRow == 10))
		{
			if (word.Length > 2 && IsVnVowel(word[2]))
			{
				firstVowel = 2;
			}
		}
		// Handle "gi" onset when another vowel follows i (e.g., gia, giup, gieng)
		else if (firstVowel == 1 && char.ToLower(word[0]) == 'g' && FindVnVowel(word[1], out int gRow, out _, out _) && gRow == 5)
		{
			if (word.Length > 2 && IsVnVowel(word[2]))
			{
				firstVowel = 2;
			}
		}

		vStart = firstVowel;
		int k = vStart;
		while (k < word.Length && IsVnVowel(word[k]))
		{
			k++;
		}
		vEnd = k;

		int vLen = vEnd - vStart;
		if (vLen < 1 || vLen > 3) return false;

		// Reject multi-syllable strings without space (if any vowel appears after coda starts)
		for (int i = vEnd; i < word.Length; i++)
		{
			if (IsVnVowel(word[i])) return false;
		}

		onsetLower = word.Substring(0, vStart).ToLower();
		codaLower = word.Substring(vEnd).ToLower();
		return IsValidVnOnset(onsetLower) && IsValidVnCoda(codaLower);
	}

	private static int ChooseVnToneIndex(char[] chars, int vStart, int vEnd, bool hasCoda)
	{
		int vLen = vEnd - vStart;
		if (vLen <= 1) return vStart;

		// Check special ươ pair (both have horns -> tone always on ơ)
		for (int i = vStart; i < vEnd - 1; i++)
		{
			if (FindVnVowel(chars[i], out int r1, out _, out _) && FindVnVowel(chars[i + 1], out int r2, out _, out _))
			{
				if (r1 == 10 && r2 == 8)
				{
					return i + 1;
				}
			}
		}

		// Any vowel with hat/horn (ă, â, ê, ô, ơ, ư) takes the tone
		for (int i = vStart; i < vEnd; i++)
		{
			if (FindVnVowel(chars[i], out int r, out _, out _))
			{
				if (r == 1 || r == 2 || r == 4 || r == 7 || r == 8 || r == 10)
				{
					return i;
				}
			}
		}

		if (vLen == 3)
		{
			return vStart + 1;
		}

		// vLen == 2 without hat/horn
		if (hasCoda)
		{
			return vStart + 1;
		}

		FindVnVowel(chars[vStart], out int row0, out _, out _);
		FindVnVowel(chars[vStart + 1], out int row1, out _, out _);
		if ((row0 == 6 && row1 == 0) || (row0 == 6 && row1 == 3) || (row0 == 9 && row1 == 11))
		{
			// oa, oe, uy -> modern tone placement on 2nd vowel
			return vStart + 1;
		}
		return vStart;
	}

	private static void ReanchorToneIfPresent(char[] chars, int vStart, int vEnd, bool hasCoda)
	{
		int foundTone = 0;
		int foundIdx = -1;
		for (int i = vStart; i < vEnd; i++)
		{
			if (FindVnVowel(chars[i], out int r, out int t, out bool up) && t != 0)
			{
				foundTone = t;
				foundIdx = i;
				chars[i] = MakeVnVowel(r, 0, up);
				break;
			}
		}
		if (foundTone != 0 && foundIdx >= 0)
		{
			int targetIdx = ChooseVnToneIndex(chars, vStart, vEnd, hasCoda);
			if (FindVnVowel(chars[targetIdx], out int tr, out _, out bool tup))
			{
				chars[targetIdx] = MakeVnVowel(tr, foundTone, tup);
			}
		}
	}

	private bool TryApplyTelexChar(char ch)
	{
		if (caretPos <= 0 || caretPos > text.Length) return false;
		char lowerCh = char.ToLower(ch);
		if (lowerCh != 'a' && lowerCh != 'e' && lowerCh != 'o' && lowerCh != 'w' && lowerCh != 'd' &&
			lowerCh != 's' && lowerCh != 'f' && lowerCh != 'r' && lowerCh != 'x' && lowerCh != 'j' && lowerCh != 'z')
		{
			return false;
		}

		// Find contiguous letter word right before caretPos
		int wordStart = caretPos;
		while (wordStart > 0 && char.IsLetter(text[wordStart - 1]))
		{
			wordStart--;
		}
		int wordLen = caretPos - wordStart;
		if (wordLen <= 0 || wordLen > 12) return false;

		string word = text.Substring(wordStart, wordLen);
		char[] chars = word.ToCharArray();

		// 1. Handle 'd' -> 'đ' (and 'đ' + 'd' -> undo 'dd')
		if (lowerCh == 'd')
		{
			char first = chars[0];
			char firstLower = char.ToLower(first);
			if (firstLower == 'd' || firstLower == 'đ')
			{
				bool canTransformD = (wordLen == 1);
				if (!canTransformD && ParseVnSyllable(word, out string oL, out _, out _, out _) && (oL == "d" || oL == "đ"))
				{
					canTransformD = true;
				}
				if (canTransformD)
				{
					if (firstLower == 'd')
					{
						chars[0] = char.IsUpper(first) ? 'Đ' : 'đ';
						ReplaceWordBeforeCaret(wordStart, new string(chars));
						return true;
					}
					else
					{
						chars[0] = char.IsUpper(first) ? 'D' : 'd';
						if (text.Length < maxTextLenght)
						{
							ReplaceWordBeforeCaret(wordStart, new string(chars) + ch);
							return true;
						}
					}
				}
			}
			return false;
		}

		if (!ParseVnSyllable(word, out _, out int vStart, out int vEnd, out string codaLower))
		{
			return false;
		}
		bool hasCoda = codaLower.Length > 0;

		// 2. Vowel hat/horn modifiers: aa->â, ee->ê, oo->ô, w->ă/ơ/ư/ươ
		if (lowerCh == 'a' || lowerCh == 'e' || lowerCh == 'o')
		{
			int baseRow = (lowerCh == 'a') ? 0 : ((lowerCh == 'e') ? 3 : 6);
			int hatRow = (lowerCh == 'a') ? 2 : ((lowerCh == 'e') ? 4 : 7);
			int altRow = (lowerCh == 'a') ? 1 : ((lowerCh == 'o') ? 8 : -1);

			for (int i = vEnd - 1; i >= vStart; i--)
			{
				if (FindVnVowel(chars[i], out int r, out int t, out bool up))
				{
					if (r == baseRow || (altRow >= 0 && r == altRow))
					{
						chars[i] = MakeVnVowel(hatRow, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, new string(chars));
						return true;
					}
					if (r == hatRow)
					{
						// Undo hat and insert literal key
						chars[i] = MakeVnVowel(baseRow, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						if (text.Length < maxTextLenght)
						{
							ReplaceWordBeforeCaret(wordStart, new string(chars) + ch);
						}
						else
						{
							ReplaceWordBeforeCaret(wordStart, new string(chars));
						}
						return true;
					}
				}
			}
			return false;
		}

		if (lowerCh == 'w')
		{
			// Special pair uo + w -> ươ (and ươ + w -> undo uow)
			for (int i = vStart; i < vEnd - 1; i++)
			{
				if (FindVnVowel(chars[i], out int r1, out int t1, out bool up1) &&
					FindVnVowel(chars[i + 1], out int r2, out int t2, out bool up2))
				{
					bool isU = (r1 == 9 || r1 == 10);
					bool isO = (r2 == 6 || r2 == 7 || r2 == 8);
					if (isU && isO)
					{
						if (r1 == 10 && r2 == 8)
						{
							chars[i] = MakeVnVowel(9, t1, up1);
							chars[i + 1] = MakeVnVowel(6, t2, up2);
							ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
							ReplaceWordBeforeCaret(wordStart, (text.Length < maxTextLenght) ? (new string(chars) + ch) : new string(chars));
							return true;
						}
						chars[i] = MakeVnVowel(10, t1, up1);
						chars[i + 1] = MakeVnVowel(8, t2, up2);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, new string(chars));
						return true;
					}
				}
			}

			// Single vowel w: a->ă, o->ơ, u->ư
			for (int i = vEnd - 1; i >= vStart; i--)
			{
				if (FindVnVowel(chars[i], out int r, out int t, out bool up))
				{
					if (r == 0 || r == 2)
					{
						chars[i] = MakeVnVowel(1, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, new string(chars));
						return true;
					}
					if (r == 1)
					{
						chars[i] = MakeVnVowel(0, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, (text.Length < maxTextLenght) ? (new string(chars) + ch) : new string(chars));
						return true;
					}
					if (r == 6 || r == 7)
					{
						chars[i] = MakeVnVowel(8, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, new string(chars));
						return true;
					}
					if (r == 8)
					{
						chars[i] = MakeVnVowel(6, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, (text.Length < maxTextLenght) ? (new string(chars) + ch) : new string(chars));
						return true;
					}
					if (r == 9)
					{
						chars[i] = MakeVnVowel(10, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, new string(chars));
						return true;
					}
					if (r == 10)
					{
						chars[i] = MakeVnVowel(9, t, up);
						ReanchorToneIfPresent(chars, vStart, vEnd, hasCoda);
						ReplaceWordBeforeCaret(wordStart, (text.Length < maxTextLenght) ? (new string(chars) + ch) : new string(chars));
						return true;
					}
				}
			}
			return false;
		}

		// 3. Tone marks: s=1, f=2, r=3, x=4, j=5, z=0
		int targetTone = lowerCh switch
		{
			's' => 1,
			'f' => 2,
			'r' => 3,
			'x' => 4,
			'j' => 5,
			_ => 0
		};

		int existingTone = 0;
		int existingIdx = -1;
		for (int i = vStart; i < vEnd; i++)
		{
			if (FindVnVowel(chars[i], out _, out int t, out _) && t != 0)
			{
				existingTone = t;
				existingIdx = i;
				break;
			}
		}

		if (targetTone == 0)
		{
			if (existingTone != 0 && existingIdx >= 0 && FindVnVowel(chars[existingIdx], out int er, out _, out bool eup))
			{
				chars[existingIdx] = MakeVnVowel(er, 0, eup);
				ReplaceWordBeforeCaret(wordStart, new string(chars));
				return true;
			}
			return false;
		}

		if (existingTone == targetTone && existingIdx >= 0)
		{
			// Double-tap tone key -> remove tone and append literal character
			if (FindVnVowel(chars[existingIdx], out int er, out _, out bool eup))
			{
				chars[existingIdx] = MakeVnVowel(er, 0, eup);
			}
			ReplaceWordBeforeCaret(wordStart, (text.Length < maxTextLenght) ? (new string(chars) + ch) : new string(chars));
			return true;
		}

		if (existingIdx >= 0 && FindVnVowel(chars[existingIdx], out int oldR, out _, out bool oldUp))
		{
			chars[existingIdx] = MakeVnVowel(oldR, 0, oldUp);
		}
		int toneIdx = ChooseVnToneIndex(chars, vStart, vEnd, hasCoda);
		if (FindVnVowel(chars[toneIdx], out int newR, out _, out bool newUp))
		{
			chars[toneIdx] = MakeVnVowel(newR, targetTone, newUp);
			ReplaceWordBeforeCaret(wordStart, new string(chars));
			return true;
		}
		return false;
	}

	private void ReplaceWordBeforeCaret(int wordStart, string replacement)
	{
		string before = text.Substring(0, wordStart);
		string after = (caretPos < text.Length) ? text.Substring(caretPos) : string.Empty;
		text = before + replacement + after;
		caretPos = wordStart + replacement.Length;
		setPasswordTest();
		setOffset(0);
		if (kb != null)
		{
			kb.text = text;
		}
	}

	private void TryReanchorToneAfterAppend()
	{
		if (caretPos <= 1 || caretPos > text.Length) return;
		int wordStart = caretPos;
		while (wordStart > 0 && char.IsLetter(text[wordStart - 1]))
		{
			wordStart--;
		}
		int wordLen = caretPos - wordStart;
		if (wordLen < 3 || wordLen > 12) return;

		string word = text.Substring(wordStart, wordLen);
		if (!ParseVnSyllable(word, out _, out int vStart, out int vEnd, out string codaLower)) return;

		char[] chars = word.ToCharArray();
		int existingTone = 0;
		int existingIdx = -1;
		for (int i = vStart; i < vEnd; i++)
		{
			if (FindVnVowel(chars[i], out _, out int t, out _) && t != 0)
			{
				existingTone = t;
				existingIdx = i;
				break;
			}
		}
		if (existingTone == 0 || existingIdx < 0) return;

		int idealIdx = ChooseVnToneIndex(chars, vStart, vEnd, codaLower.Length > 0);
		if (idealIdx != existingIdx)
		{
			ReanchorToneIfPresent(chars, vStart, vEnd, codaLower.Length > 0);
			ReplaceWordBeforeCaret(wordStart, new string(chars));
		}
	}

	public void inputUnicodeChar(char ch, bool useTelex)
	{
		if (inputType == INPUT_TYPE_NUMERIC && (ch < '0' || ch > '9'))
		{
			return;
		}
		if ((inputType == INPUT_TYPE_PASSWORD || inputType == INPUT_ALPHA_NUMBER_ONLY) &&
			(ch < '0' || ch > '9') && (ch < 'A' || ch > 'Z') && (ch < 'a' || ch > 'z'))
		{
			return;
		}
		if (useTelex && inputType == INPUT_TYPE_ANY && TryApplyTelexChar(ch))
		{
			return;
		}
		if (text.Length < maxTextLenght)
		{
			string newText = text.Substring(0, caretPos) + ch;
			if (caretPos < text.Length)
			{
				newText += text.Substring(caretPos);
			}
			text = newText;
			caretPos++;
			setPasswordTest();
			setOffset(0);
			if (useTelex && inputType == INPUT_TYPE_ANY && char.IsLetter(ch))
			{
				TryReanchorToneAfterAppend();
			}
		}
		if (kb != null)
		{
			kb.text = text;
		}
	}

	public void clearAll()
	{
		if (caretPos > 0 && text.Length > 0)
		{
			text = text.Substring(0, text.Length - 1);
			caretPos--;
			setOffset();
			setPasswordTest();
			setFocusWithKb(isFocus: true);
			if (kb != null)
			{
				kb.text = string.Empty;
			}
		}
	}

	public void setOffset()
	{
		if (paintedText != null && mFont.tahoma_8b != null)
		{
			if (inputType == INPUT_TYPE_PASSWORD)
			{
				paintedText = passwordText;
			}
			else
			{
				paintedText = text;
			}
			if (offsetX < 0 && mFont.tahoma_8b.getWidth(paintedText) + offsetX < width - TEXT_GAP_X - 13 - typingModeAreaWidth)
			{
				offsetX = width - 10 - typingModeAreaWidth - mFont.tahoma_8b.getWidth(paintedText);
			}
			if (offsetX + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos)) <= 0)
			{
				offsetX = -mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos));
				offsetX += 40;
			}
			else if (offsetX + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos)) >= width - 12 - typingModeAreaWidth)
			{
				offsetX = width - 10 - typingModeAreaWidth - mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos)) - 2 * TEXT_GAP_X;
			}
			if (offsetX > 0)
			{
				offsetX = 0;
			}
		}
	}

	private void keyPressedAny(int keyCode)
	{
		string[] array = ((inputType != INPUT_TYPE_PASSWORD && inputType != INPUT_ALPHA_NUMBER_ONLY) ? print : printA);
		if (keyCode == lastKey)
		{
			indexOfActiveChar = (indexOfActiveChar + 1) % array[keyCode - 48].Length;
			char c = array[keyCode - 48][indexOfActiveChar];
			string text = string.Concat(arg1: (mode == 0) ? char.ToLower(c) : ((mode == 1) ? char.ToUpper(c) : ((mode != 2) ? array[keyCode - 48][array[keyCode - 48].Length - 1] : char.ToUpper(c))), arg0: this.text.Substring(0, caretPos - 1));
			if (caretPos < this.text.Length)
			{
				text += this.text.Substring(caretPos, this.text.Length);
			}
			this.text = text;
			keyInActiveState = MAX_TIME_TO_CONFIRM_KEY[typeXpeed];
			setPasswordTest();
		}
		else if (this.text.Length < maxTextLenght)
		{
			if (mode == 1 && lastKey != -1984)
			{
				mode = 0;
			}
			indexOfActiveChar = 0;
			char c2 = array[keyCode - 48][indexOfActiveChar];
			string text2 = string.Concat(arg1: (mode == 0) ? char.ToLower(c2) : ((mode == 1) ? char.ToUpper(c2) : ((mode != 2) ? array[keyCode - 48][array[keyCode - 48].Length - 1] : char.ToUpper(c2))), arg0: this.text.Substring(0, caretPos));
			if (caretPos < this.text.Length)
			{
				text2 += this.text.Substring(caretPos, this.text.Length);
			}
			this.text = text2;
			keyInActiveState = MAX_TIME_TO_CONFIRM_KEY[typeXpeed];
			caretPos++;
			setPasswordTest();
			setOffset();
		}
		lastKey = keyCode;
	}

	private void keyPressedAscii(int keyCode)
	{
		if ((inputType == INPUT_TYPE_PASSWORD || inputType == INPUT_ALPHA_NUMBER_ONLY) && (keyCode < 48 || keyCode > 57) && (keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 122))
		{
			return;
		}
		if (this.text.Length < maxTextLenght)
		{
			string text = this.text.Substring(0, caretPos) + (char)keyCode;
			if (caretPos < this.text.Length)
			{
				text += this.text.Substring(caretPos, this.text.Length - caretPos);
			}
			this.text = text;
			caretPos++;
			setPasswordTest();
			setOffset(0);
		}
		if (kb != null)
		{
			kb.text = this.text;
		}
	}

	public static void setMode()
	{
		mode++;
		if (mode > 3)
		{
			mode = 0;
		}
		lastKey = changeModeKey;
		timeChangeMode = Environment.TickCount / 1000;
	}

	private void setDau()
	{
		timeDau = Environment.TickCount / 100;
		if (indexDau == -1)
		{
			for (int num = caretPos; num > 0; num--)
			{
				char c = this.text[num - 1];
				for (int i = 0; i < printDau.Length; i++)
				{
					char c2 = printDau[i];
					if (c == c2)
					{
						indexTemplate = i;
						indexCong = 0;
						indexDau = num - 1;
						return;
					}
				}
			}
			indexDau = -1;
		}
		else
		{
			indexCong++;
			if (indexCong >= 6)
			{
				indexCong = 0;
			}
			string text = this.text.Substring(0, indexDau);
			string text2 = this.text.Substring(indexDau + 1);
			string text3 = printDau.Substring(indexTemplate + indexCong, 1);
			this.text = text + text3 + text2;
		}
	}

	public bool keyPressed(int keyCode)
	{
		if (Main.isPC && keyCode == -8)
		{
			clearKeyWhenPutText(-8);
			return true;
		}
		if (keyCode == 8 || keyCode == -8 || keyCode == 204)
		{
			clear();
			return true;
		}
		if (isQwerty && keyCode >= 32)
		{
			keyPressedAscii(keyCode);
			return false;
		}
		if (keyCode == changeDau && inputType == INPUT_TYPE_ANY)
		{
			setDau();
			return false;
		}
		if (keyCode == 42)
		{
			keyCode = 58;
		}
		if (keyCode == 35)
		{
			keyCode = 59;
		}
		if (keyCode >= 48 && keyCode <= 59)
		{
			if (inputType == INPUT_TYPE_ANY || inputType == INPUT_TYPE_PASSWORD || inputType == INPUT_ALPHA_NUMBER_ONLY)
			{
				keyPressedAny(keyCode);
			}
			else if (inputType == INPUT_TYPE_NUMERIC)
			{
				keyPressedAscii(keyCode);
				keyInActiveState = 1;
			}
		}
		else
		{
			indexOfActiveChar = 0;
			lastKey = -1984;
			if (keyCode == 14 && !lockArrow)
			{
				if (caretPos > 0)
				{
					caretPos--;
					setOffset(0);
					showCaretCounter = MAX_SHOW_CARET_COUNER;
					return false;
				}
			}
			else if (keyCode == 15 && !lockArrow)
			{
				if (caretPos < text.Length)
				{
					caretPos++;
					setOffset(0);
					showCaretCounter = MAX_SHOW_CARET_COUNER;
					return false;
				}
			}
			else
			{
				if (keyCode == 19)
				{
					clear();
					return false;
				}
				lastKey = keyCode;
			}
		}
		return true;
	}

	public void setOffset(int index)
	{
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			paintedText = passwordText;
		}
		else
		{
			paintedText = text;
		}
		int num = mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos));
		switch (index)
		{
		case -1:
			if (num + offsetX < 15 && caretPos > 0 && caretPos < paintedText.Length)
			{
				offsetX += mFont.tahoma_8b.getWidth(paintedText.Substring(caretPos, 1));
			}
			break;
		case 1:
			if (num + offsetX > width - 25 && caretPos < paintedText.Length && caretPos > 0)
			{
				offsetX -= mFont.tahoma_8b.getWidth(paintedText.Substring(caretPos - 1, 1));
			}
			break;
		default:
			offsetX = -(num - (width - 12));
			break;
		}
		if (offsetX > 0)
		{
			offsetX = 0;
		}
		else if (offsetX < 0)
		{
			int num2 = mFont.tahoma_8b.getWidth(paintedText) - (width - 12);
			if (offsetX < -num2)
			{
				offsetX = -num2;
			}
		}
	}

	public void paintInputTf(mGraphics g, bool iss, int x, int y, int w, int h, int xText, int yText, string text, string info)
	{
		g.setColor(0);
		if (iss)
		{
			g.drawRegion(imgTf, 0, 81, 29, 27, 0, x, y, 0);
			g.drawRegion(imgTf, 0, 135, 29, 27, 0, x + w - 29, y, 0);
			g.drawRegion(imgTf, 0, 108, 29, 27, 0, x + w - 58, y, 0);
			for (int i = 0; i < (w - 58) / 29; i++)
			{
				g.drawRegion(imgTf, 0, 108, 29, 27, 0, x + 29 + i * 29, y, 0);
			}
		}
		else
		{
			g.drawRegion(imgTf, 0, 0, 29, 27, 0, x, y, 0);
			g.drawRegion(imgTf, 0, 54, 29, 27, 0, x + w - 29, y, 0);
			g.drawRegion(imgTf, 0, 27, 29, 27, 0, x + w - 58, y, 0);
			for (int j = 0; j < (w - 58) / 29; j++)
			{
				g.drawRegion(imgTf, 0, 27, 29, 27, 0, x + 29 + j * 29, y, 0);
			}
		}
		g.setClip(x + 3, y + 1, w - 4, h);
		if (text != null && !text.Equals(string.Empty))
		{
			mFont.tahoma_8b.drawString(g, text, xText, yText, 0);
		}
		else if (info != null)
		{
			if (iss)
			{
				mFont.tahoma_7b_focus.drawString(g, info, xText, yText, 0);
			}
			else
			{
				mFont.tahoma_7b_unfocus.drawString(g, info, xText, yText, 0);
			}
		}
	}

	public void paint(mGraphics g)
	{
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		bool flag = isFocused();
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			paintedText = passwordText;
		}
		else
		{
			paintedText = text;
		}
		paintInputTf(g, flag, x, y - 1, width, height + 5, TEXT_GAP_X + offsetX + x + 1, y + (height - mFont.tahoma_8b.getHeight()) / 2 + 2, paintedText, name);
		g.setClip(x + 3, y + 1, width - 4, height - 2);
		g.setColor(0);
		if (flag && isPaintMouse && isPaintCarret)
		{
			if (keyInActiveState == 0 && (showCaretCounter > 0 || counter / CARET_SHOWING_TIME % 4 == 0))
			{
				g.setColor(7999781);
				g.fillRect(TEXT_GAP_X + 1 + offsetX + x + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos) + "a") - CARET_WIDTH - mFont.tahoma_8b.getWidth("a"), y + (height - CARET_HEIGHT) / 2 + 5, CARET_WIDTH, CARET_HEIGHT);
			}
			GameCanvas.resetTrans(g);
			if (text != null && text.Length > 0 && GameCanvas.isTouch)
			{
				g.drawImage(GameCanvas.imgClear, x + width - 13, y + height / 2 + 3, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
	}

	private bool isFocused()
	{
		return isFocus;
	}

	public string subString(string str, int index, int indexTo)
	{
		if (index >= 0 && indexTo > str.Length - 1)
		{
			return str.Substring(index);
		}
		if (index < 0 || index > str.Length - 1 || indexTo < 0 || indexTo > str.Length - 1)
		{
			return string.Empty;
		}
		string text = string.Empty;
		for (int i = index; i < indexTo; i++)
		{
			text += str[i];
		}
		return text;
	}

	private void setPasswordTest()
	{
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			passwordText = string.Empty;
			for (int i = 0; i < text.Length; i++)
			{
				passwordText += "*";
			}
			if (keyInActiveState > 0 && caretPos > 0)
			{
				passwordText = passwordText.Substring(0, caretPos - 1) + text[caretPos - 1] + passwordText.Substring(caretPos, passwordText.Length);
			}
		}
	}

    public void update()
	{
		if (ModFunc.isOpenAccMAnager)
        {
			return;
        }
		isPaintCarret = true;
		if (Main.isPC)
		{
			if (timeDelayKyCode > 0)
			{
				timeDelayKyCode--;
			}
			if (timeDelayKyCode <= 0)
			{
				timeDelayKyCode = 0;
			}
		}
		if (kb != null && currentTField == this)
		{
			if (kb.text.Length < 40 && isFocus)
			{
				setText(kb.text);
			}
			if (kb.status == TouchScreenKeyboard.Status.Done && cmdDoneAction != null)
            {
                cmdDoneAction.performAction();
			}
		}
		counter++;
		if (keyInActiveState > 0)
		{
			keyInActiveState--;
			if (keyInActiveState == 0)
			{
				indexOfActiveChar = 0;
				if (mode == 1 && lastKey != changeModeKey && isFocus)
				{
					mode = 0;
				}
				lastKey = -1984;
				setPasswordTest();
			}
		}
		if (showCaretCounter > 0)
		{
			showCaretCounter--;
		}
		if (GameCanvas.isPointerJustRelease)
		{
			setTextBox();
		}
		if (indexDau != -1 && Environment.TickCount / 100 - timeDau > 5)
		{
			indexDau = -1;
		}
	}

	public void setTextBox()
	{
		if (GameCanvas.isPointerHoldIn(x + width - 20, y, 40, height))
		{
			clearAllText();
			isFocus = true;
		}
		else if (GameCanvas.isPointerHoldIn(x, y, width - 20, height))
		{
			setFocusWithKb(isFocus: true);
		}
		else
		{
			setFocus(isFocus: false);
		}
	}

	public void setFocus(bool isFocus)
	{
		if (this.isFocus != isFocus)
		{
			mode = 0;
		}
		lastKey = -1984;
		timeChangeMode = (int)(DateTime.Now.Ticks / 1000);
		this.isFocus = isFocus;
		if (isFocus)
		{
			currentTField = this;
			if (kb != null)
			{
				kb.text = currentTField.text;
			}
		}
	}

	public void setFocusWithKb(bool isFocus)
	{
		if (this.isFocus != isFocus)
		{
			mode = 0;
		}
		lastKey = -1984;
		timeChangeMode = (int)(DateTime.Now.Ticks / 1000);
		this.isFocus = isFocus;
		if (isFocus)
		{
			currentTField = this;
		}
		else if (currentTField == this)
		{
			currentTField = null;
		}
		if (Thread.CurrentThread.Name == Main.mainThreadName && currentTField != null)
		{
			this.isFocus = true;
            TouchScreenKeyboard.hideInput = !currentTField.showSubTextField;
			TouchScreenKeyboardType t = (inputType == INPUT_TYPE_ANY) ? TouchScreenKeyboardType.Default : TouchScreenKeyboardType.ASCIICapable;
			if (inputType == INPUT_TYPE_NUMERIC)
			{
				t = TouchScreenKeyboardType.NumberPad;
			}
			bool type = false;
			if (inputType == INPUT_TYPE_PASSWORD)
			{
				type = true;
			}
			if (!Main.isPC || Main.isIPhone) {
                kb = TouchScreenKeyboard.Open(currentTField.text, t, false, false, type, false, currentTField.name);
                if (kb != null)
                {
                    kb.text = currentTField.text;
                }
			}
        }
	}

	public string getText()
	{
		return text;
	}

	public void clearKb()
	{
		if (kb != null)
		{
			kb.text = string.Empty;
		}
	}

	public void setText(string text)
	{
		if (text != null)
		{
			lastKey = -1984;
			keyInActiveState = 0;
			indexOfActiveChar = 0;
			this.text = text;
			paintedText = text;
			//if (text == string.Empty)
			//{
			//	TouchScreenKeyboard.Clear();
			//}
			setPasswordTest();
			caretPos = text.Length;
			setOffset();
		}
	}

	public void insertText(string text)
	{
		this.text = this.text.Substring(0, caretPos) + text + this.text.Substring(caretPos);
		setPasswordTest();
		caretPos += text.Length;
		setOffset();
	}

	public int getMaxTextLenght()
	{
		return maxTextLenght;
	}

	public void setMaxTextLenght(int maxTextLenght)
	{
		this.maxTextLenght = maxTextLenght;
	}

	public int getIputType()
	{
		return inputType;
	}

	public void setIputType(int iputType)
	{
		inputType = iputType;
		setMaxTextLenght(500);
	}

	public void perform(int idAction, object p)
	{
		if (idAction == 1000)
		{
			clear();
		}
	}
}

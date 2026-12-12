using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace Station_System.PL
{
	public static class PetroXIcons
	{
		private static readonly Dictionary<string, Image> menuImages = new Dictionary<string, Image>();
		private static readonly Dictionary<string, Image> buttonImages = new Dictionary<string, Image>();
		private static readonly ConditionalWeakTable<Control, object> buttonHooks = new ConditionalWeakTable<Control, object>();

		public static string ButtonKind(string name, string caption)
		{
			return RecognizedButtonKind(name, caption) ?? "receipt";
		}

		private static string RecognizedButtonKind(string name, string caption)
		{
			string text = (caption ?? string.Empty).Replace("&", string.Empty).Replace("ـ", string.Empty).Trim();
			string id = (name ?? string.Empty).ToLowerInvariant();
            if (id == "btnsend" || text == "ترحيل" || text == "ترحيل الفارق") return "post";
            if (id == "btnunsend" || text.Contains("إلغاء الترحيل") || text.Contains("الغاء الترحيل")) return "unpost";
            if (id == "btnserver") return "edit";
            if (id == "checkconn") return "search";
            if (id == "btnconnectdb") return "match";
            if (id == "btnrestoredb" || id == "resetdisplay") return "refresh";
            if (id == "btnstartpetrox") return "view";
			if (text.Contains("إلغاء") || text.Contains("الغاء") || text.Contains("إبطال")) return "cancel";
			if (text.Contains("إقفال") || text.Contains("اقفال")) return "lock";
			if (text.Contains("إغلاق") || text.Contains("اغلاق") || text.Contains("خروج")) return "exit";
			if (text.Contains("مطابقة")) return "match";
			if (text.Contains("طباعة") || text.StartsWith("طبع")) return "print";
			if (text.Contains("تحديد") || id.Contains("selectall")) return "select";
			if (text.Contains("حفظ")) return "save";
			if (text.Contains("إضافة") || text.Contains("اضافة")) return "add";
			if (text.Contains("جديد")) return "new";
			if (text.Contains("تعديل") || text.Contains("استبدال")) return "edit";
			if (text.Contains("حذف") || text.Contains("إزالة") || text.Contains("ازالة")) return "delete";
			if (text.Contains("تحديث") || text.Contains("تجديد")) return "refresh";
			if (text.Contains("بحث")) return "search";
			if (text.Contains("حسابات")) return "accounts";
			if (text.Contains("سجل")) return "clock";
			if (text.Contains("تحويل") || text.Contains("نقل")) return "exchange";
			if (text.Contains("عرض")) return "view";
			if (text == "◀" || id.Contains("previous")) return "previous";
			if (text == "▶" || id.Contains("next")) return "next";
			if (id.Contains("save")) return "save";
			if (id.Contains("new") || id.Contains("add")) return "new";
			if (id.Contains("edit") || id.Contains("modify")) return "edit";
			if (id.Contains("delete") || id.Contains("remove")) return "delete";
			if (id.Contains("refresh")) return "refresh";
			if (id.Contains("print")) return "print";
			if (id.Contains("search") || id.Contains("find")) return "search";
			if (id.Contains("history")) return "clock";
			if (id.Contains("transfer")) return "exchange";
			if (id.Contains("close") || id.Contains("cancel")) return "close";
			return null;
		}

		public static void ApplyButton(Control control)
		{
			if (control == null || control.IsDisposed || !(control is Button) && !(control is ButtonX)) return;
			if (!buttonHooks.TryGetValue(control, out object hook))
			{
				buttonHooks.Add(control, new object());
				control.TextChanged += ButtonVisualChanged;
				control.FontChanged += ButtonVisualChanged;
				control.ForeColorChanged += ButtonVisualChanged;
			}
			bool captionHasLetters = false;
			foreach (char character in control.Text ?? string.Empty) if (char.IsLetter(character)) { captionHasLetters = true; break; }
			if (!captionHasLetters) return;
			string kind = RecognizedButtonKind(control.Name, control.Text);
			if (kind == null) return;
			var template = PetroXActionTemplate.For(control);
            int size = template == null ? Math.Max(12, (int)Math.Ceiling(16f * PetroXDisplay.DesignScaleFactor(control))) : PetroXActionTemplate.IconSize(control);
			Color color = control.ForeColor;
			string key = kind + ":" + size + ":" + color.ToArgb();
			Image glyph;
			if (template != null) glyph = template.ImageAt(size);
			else if (!buttonImages.TryGetValue(key, out glyph))
			{
				glyph = Create(kind, size, color);
				buttonImages.Add(key, glyph);
			}
			if (control is Button button)
			{
				button.Image = glyph;
				button.TextImageRelation = TextImageRelation.ImageBeforeText;
				button.ImageAlign = button.RightToLeft == RightToLeft.Yes ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
			}
			else if (control is ButtonX dotNet)
			{
				dotNet.Symbol = string.Empty;
				dotNet.Image = glyph;
				dotNet.ImageTextSpacing = 3;
			}
		}

		private static void ButtonVisualChanged(object sender, EventArgs e) { ApplyButton(sender as Control); }

		public static Image Menu(string name)
		{
			if (!menuImages.TryGetValue(name, out var value))
			{
				object obj;
				switch (name)
				{
				default:
					obj = (name.Contains("محطات") ? "fuel" : (name.Contains("احصائ") ? "chart" : "grid"));
					break;
				case "toolStripMenuItem4":
					obj = "grid";
					break;
				case "toolStripMenuItem3":
					obj = "folder";
					break;
				case "ts9":
					obj = "settings";
					break;
				case "ts8":
					obj = "shield";
					break;
				case "ts7":
					obj = "chart";
					break;
				case "ts6":
					obj = "chart";
					break;
				case "ts2":
					obj = "receipt";
					break;
				case "ts3":
					obj = "exchange";
					break;
				case "ts5":
					obj = "accounts";
					break;
				}
				string kind = (string)obj;
				value = Create(kind, 34, Color.FromArgb(98, 206, 255));
				menuImages.Add(name, value);
			}
			return value;
		}

		public static Bitmap Create(string kind, int size, Color color)
		{
			Bitmap bitmap = new Bitmap(size, size);
			using (Graphics g = Graphics.FromImage(bitmap))
			{
				Draw(g, new RectangleF(0f, 0f, size, size), color, kind);
			}
			return bitmap;
		}

		public static void Draw(Graphics g, RectangleF rect, Color color, string kind)
		{
			// Unthemed surfaces (including login) keep their original single-color artwork.
			switch (kind)
			{
			case "exit": case "cancel": kind = "close"; break;
			case "add": kind = "new"; break;
			case "view": kind = "receipt"; break;
			case "match": kind = "select"; break;
			case "lock": kind = "shield"; break;
			}
			GraphicsState gstate = g.Save();
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.TranslateTransform(rect.X, rect.Y);
			g.ScaleTransform(rect.Width / 32f, rect.Height / 32f);
			using (Pen pen = new Pen(color, 1.8f))
			{
				LineCap startCap = (pen.EndCap = LineCap.Round);
				pen.StartCap = startCap;
				pen.LineJoin = LineJoin.Round;
				switch (kind)
				{
				case "save":
					g.DrawLines(pen, new[] { new PointF(5, 4), new PointF(24, 4), new PointF(28, 8), new PointF(28, 28), new PointF(4, 28), new PointF(4, 4), new PointF(5, 4) });
					g.DrawRectangle(pen, 9, 4, 13, 9);
					g.DrawLine(pen, 18, 6, 18, 11);
					g.DrawRectangle(pen, 9, 19, 14, 9);
					break;
				case "new":
					g.DrawLines(pen, new[] { new PointF(7, 4), new PointF(20, 4), new PointF(25, 9), new PointF(25, 28), new PointF(7, 28), new PointF(7, 4) });
					g.DrawLines(pen, new[] { new PointF(20, 4), new PointF(20, 9), new PointF(25, 9) });
					g.DrawLine(pen, 11, 19, 21, 19);
					g.DrawLine(pen, 16, 14, 16, 24);
					break;
				case "edit":
					g.DrawLines(pen, new[] { new PointF(5, 21), new PointF(22, 4), new PointF(28, 10), new PointF(11, 27), new PointF(4, 28), new PointF(5, 21) });
					g.DrawLine(pen, 19, 7, 25, 13);
					g.DrawLine(pen, 6, 21, 11, 26);
					break;
				case "delete":
					g.DrawLine(pen, 5, 8, 27, 8);
					g.DrawLines(pen, new[] { new PointF(8, 8), new PointF(10, 28), new PointF(22, 28), new PointF(24, 8) });
					g.DrawLines(pen, new[] { new PointF(12, 7), new PointF(12, 4), new PointF(20, 4), new PointF(20, 7) });
					g.DrawLine(pen, 13, 13, 14, 23);
					g.DrawLine(pen, 19, 13, 18, 23);
					break;
				case "refresh":
					g.DrawArc(pen, 6, 6, 20, 20, 210, 270);
					g.DrawLines(pen, new[] { new PointF(6, 4), new PointF(6, 11), new PointF(13, 11) });
					break;
				case "print":
					g.DrawRectangle(pen, 8, 3, 16, 8);
					g.DrawRectangle(pen, 4, 11, 24, 13);
					g.DrawRectangle(pen, 8, 20, 16, 9);
					g.DrawLine(pen, 22, 15, 24, 15);
					g.DrawLine(pen, 12, 24, 20, 24);
					break;
                case "post":
                    g.DrawRectangle(pen, 5, 3, 19, 26);
                    g.DrawLine(pen, 10, 9, 19, 9);
                    g.DrawLine(pen, 10, 14, 15, 14);
                    g.DrawLines(pen, new[] { new PointF(18, 22), new PointF(22, 26), new PointF(29, 18) });
                    break;
                case "unpost":
                    g.DrawRectangle(pen, 8, 3, 19, 26);
                    g.DrawLine(pen, 13, 9, 22, 9);
                    g.DrawLine(pen, 13, 14, 18, 14);
                    g.DrawArc(pen, 2, 17, 13, 13, 205, 250);
                    g.DrawLines(pen, new[] { new PointF(3, 17), new PointF(3, 23), new PointF(9, 23) });
                    break;
				case "previous":
					g.DrawLines(pen, new[] { new PointF(21, 5), new PointF(10, 16), new PointF(21, 27) });
					break;
				case "next":
					g.DrawLines(pen, new[] { new PointF(11, 5), new PointF(22, 16), new PointF(11, 27) });
					break;
				case "select":
					g.DrawRectangle(pen, 4, 4, 24, 24);
					g.DrawLines(pen, new[] { new PointF(8, 16), new PointF(14, 22), new PointF(24, 10) });
					break;
				case "fuel":
					g.DrawRectangle(pen, 7, 4, 12, 23);
					g.DrawRectangle(pen, 10, 7, 6, 6);
					g.DrawLine(pen, 5, 28, 21, 28);
					g.DrawLines(pen, new PointF[6]
					{
						new PointF(19f, 10f),
						new PointF(24f, 12f),
						new PointF(25f, 18f),
						new PointF(25f, 24f),
						new PointF(22f, 24f),
						new PointF(22f, 17f)
					});
					g.DrawLine(pen, 23, 7, 27, 11);
					g.DrawLine(pen, 27, 11, 27, 17);
					break;
				case "chart":
					g.DrawRectangle(pen, 4, 4, 24, 24);
					g.DrawRectangle(pen, 8, 19, 3, 5);
					g.DrawRectangle(pen, 14, 14, 3, 10);
					g.DrawRectangle(pen, 20, 10, 3, 14);
					g.DrawLines(pen, new PointF[4]
					{
						new PointF(8f, 14f),
						new PointF(13f, 10f),
						new PointF(18f, 12f),
						new PointF(23f, 7f)
					});
					break;
				default:
					if (!(kind == "database"))
					{
						switch (kind)
						{
						case "clock":
							g.DrawEllipse(pen, 6, 7, 20, 21);
							g.DrawLine(pen, 16, 11, 16, 18);
							g.DrawLine(pen, 16, 18, 20, 20);
							g.DrawLine(pen, 12, 3, 20, 3);
							g.DrawLine(pen, 16, 3, 16, 7);
							g.DrawLine(pen, 24, 6, 27, 9);
							break;
						case "users":
							g.DrawEllipse(pen, 12, 4, 8, 8);
							g.DrawArc(pen, 9, 15, 14, 20, 180, 180);
							g.DrawLine(pen, 9, 24, 9, 28);
							g.DrawLine(pen, 23, 24, 23, 28);
							g.DrawEllipse(pen, 3, 7, 6, 7);
							g.DrawArc(pen, 1, 17, 9, 17, 180, 100);
							g.DrawEllipse(pen, 23, 7, 6, 7);
							g.DrawArc(pen, 22, 17, 9, 17, 260, 100);
							break;
						case "truck":
							g.DrawRectangle(pen, 3, 7, 16, 16);
							g.DrawLines(pen, new PointF[5]
							{
								new PointF(19f, 12f),
								new PointF(25f, 12f),
								new PointF(29f, 18f),
								new PointF(29f, 23f),
								new PointF(19f, 23f)
							});
							g.DrawEllipse(pen, 6, 22, 5, 5);
							g.DrawEllipse(pen, 22, 22, 5, 5);
							break;
						default:
							if (!(kind == "accounts"))
							{
								switch (kind)
								{
								case "tools":
									g.DrawLines(pen, new PointF[6]
									{
										new PointF(6f, 4f),
										new PointF(3f, 8f),
										new PointF(23f, 28f),
										new PointF(28f, 23f),
										new PointF(8f, 3f),
										new PointF(6f, 4f)
									});
									g.DrawLine(pen, 6, 26, 25, 7);
									g.DrawEllipse(pen, 20, 3, 9, 9);
									g.DrawEllipse(pen, 3, 22, 7, 7);
									break;
								case "card":
									g.DrawRectangle(pen, 3, 6, 26, 20);
									g.DrawLine(pen, 3, 12, 29, 12);
									g.DrawLine(pen, 7, 21, 14, 21);
									break;
								case "calendar":
								{
									g.DrawRectangle(pen, 4, 6, 24, 22);
									g.DrawLine(pen, 4, 13, 28, 13);
									g.DrawLine(pen, 10, 3, 10, 9);
									g.DrawLine(pen, 22, 3, 22, 9);
									for (int l = 9; l < 27; l += 7)
									{
										for (int m = 18; m < 28; m += 6)
										{
											g.DrawRectangle(pen, l, m, 1, 1);
										}
									}
									break;
								}
								case "sun":
								{
									g.DrawEllipse(pen, 10, 10, 12, 12);
									for (int num2 = 0; num2 < 8; num2++)
									{
										double num3 = (double)num2 * Math.PI / 4.0;
										g.DrawLine(pen, 16f + (float)Math.Cos(num3) * 10f, 16f + (float)Math.Sin(num3) * 10f, 16f + (float)Math.Cos(num3) * 14f, 16f + (float)Math.Sin(num3) * 14f);
									}
									break;
								}
								case "moon":
									g.DrawArc(pen, 5, 4, 23, 24, 35, 280);
									g.DrawArc(pen, 13, 1, 18, 22, 65, 180);
									break;
								case "search":
									g.DrawEllipse(pen, 5, 4, 17, 17);
									g.DrawLine(pen, 20, 19, 28, 27);
									break;
								case "check":
									g.DrawLines(pen, new PointF[3]
									{
										new PointF(6f, 16f),
										new PointF(13f, 23f),
										new PointF(27f, 8f)
									});
									break;
								case "close":
									g.DrawLine(pen, 8, 8, 24, 24);
									g.DrawLine(pen, 8, 24, 24, 8);
									break;
								case "shield":
									g.DrawLines(pen, new PointF[9]
									{
										new PointF(16f, 3f),
										new PointF(27f, 7f),
										new PointF(26f, 19f),
										new PointF(22f, 25f),
										new PointF(16f, 29f),
										new PointF(10f, 25f),
										new PointF(6f, 19f),
										new PointF(5f, 7f),
										new PointF(16f, 3f)
									});
									g.DrawLines(pen, new PointF[3]
									{
										new PointF(10f, 15f),
										new PointF(15f, 20f),
										new PointF(23f, 11f)
									});
									break;
								case "folder":
									g.DrawLines(pen, new PointF[9]
									{
										new PointF(3f, 10f),
										new PointF(3f, 6f),
										new PointF(13f, 6f),
										new PointF(17f, 10f),
										new PointF(29f, 10f),
										new PointF(26f, 27f),
										new PointF(4f, 27f),
										new PointF(3f, 10f),
										new PointF(29f, 10f)
									});
									break;
								case "receipt":
								{
									g.DrawRectangle(pen, 7, 3, 18, 26);
									for (int n = 10; n <= 23; n += 6)
									{
										g.DrawLine(pen, 11, n, 21, n);
									}
									break;
								}
								case "exchange":
									g.DrawLines(pen, new PointF[3]
									{
										new PointF(4f, 10f),
										new PointF(27f, 10f),
										new PointF(21f, 4f)
									});
									g.DrawLines(pen, new PointF[3]
									{
										new PointF(28f, 22f),
										new PointF(5f, 22f),
										new PointF(11f, 28f)
									});
									break;
								case "settings":
								{
									g.DrawEllipse(pen, 6, 6, 20, 20);
									g.DrawEllipse(pen, 12, 12, 8, 8);
									for (int k = 0; k < 8; k++)
									{
										double num = (double)k * Math.PI / 4.0;
										g.DrawLine(pen, 16f + (float)Math.Cos(num) * 10f, 16f + (float)Math.Sin(num) * 10f, 16f + (float)Math.Cos(num) * 14f, 16f + (float)Math.Sin(num) * 14f);
									}
									break;
								}
								case "gauge":
									g.DrawArc(pen, 4, 4, 24, 24, 140, 260);
									g.DrawLine(pen, 16, 17, 24, 9);
									g.DrawEllipse(pen, 14, 15, 4, 4);
									break;
								default:
								{
									for (int i = 5; i < 28; i += 13)
									{
										for (int j = 5; j < 28; j += 13)
										{
											g.DrawRectangle(pen, i, j, 9, 9);
										}
									}
									break;
								}
								}
								break;
							}
							goto case "balance";
						case "balance":
							g.DrawLine(pen, 16, 4, 16, 28);
							g.DrawLine(pen, 10, 28, 22, 28);
							g.DrawLine(pen, 5, 8, 27, 8);
							g.DrawLines(pen, new PointF[4]
							{
								new PointF(8f, 8f),
								new PointF(3f, 20f),
								new PointF(13f, 20f),
								new PointF(8f, 8f)
							});
							g.DrawLines(pen, new PointF[4]
							{
								new PointF(24f, 8f),
								new PointF(19f, 20f),
								new PointF(29f, 20f),
								new PointF(24f, 8f)
							});
							g.DrawArc(pen, 3, 17, 10, 7, 0, 180);
							g.DrawArc(pen, 19, 17, 10, 7, 0, 180);
							break;
						}
						break;
					}
					goto case "tank";
				case "tank":
					g.DrawEllipse(pen, 6, 4, 20, 7);
					g.DrawLine(pen, 6, 7, 6, 25);
					g.DrawLine(pen, 26, 7, 26, 25);
					g.DrawArc(pen, 6, 12, 20, 7, 0, 180);
					g.DrawArc(pen, 6, 19, 20, 9, 0, 180);
					break;
				}
			}
			g.Restore(gstate);
		}
	}
}

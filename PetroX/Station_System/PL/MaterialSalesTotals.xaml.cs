using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Windows.Controls;
using dataAcess;
using Forms=System.Windows.Forms;

namespace Station_System.PL
{
    public partial class MaterialSalesTotals : UserControl
    {
        private readonly List<MaterialCard> cards = new List<MaterialCard>();

        public MaterialSalesTotals(DataTable materials)
        {
            InitializeComponent();
            foreach (DataRow row in materials.Rows)
            {
                cards.Add(new MaterialCard(Convert.ToInt64(row["id"]), Convert.ToString(row["materialName"])));
            }
            Materials.ItemsSource = cards;
        }

        private static bool Read(object value, out decimal number)
        {
            if (value is string projected && DisplayNumbers.IsProjectedDecimal(projected))
                return decimal.TryParse(projected, NumberStyles.Number, CultureInfo.InvariantCulture, out number);

            return decimal.TryParse(Convert.ToString(value, CultureInfo.CurrentCulture),
                NumberStyles.Number, CultureInfo.CurrentCulture, out number);
        }

        internal void Update(Forms.DataGridView grid, Forms.DataGridViewCell editing = null, string input = null)
        {
            var totals = new Dictionary<long, Amounts>();
            if (grid.Columns.Contains("pumpID"))
            {
                foreach (Forms.DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow || QuickEntryPumpWorkers.ReadId(row.Cells["pumpID"].Value) == 0)
                        continue;

                    bool preview = editing != null && editing.RowIndex == row.Index;
                    bool readingEdited = preview && editing.OwningColumn.Name == "القراءة الحالية";
                    bool priceEdited = preview && editing.OwningColumn.Name == "سعر اللتر";
                    decimal current, price;
                    bool hasReading = readingEdited
                        ? decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out current)
                        : Read(row.Cells["القراءة الحالية"].Value, out current);
                    if (!hasReading || current == 0) continue;

                    bool hasPrice = priceEdited
                        ? decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out price)
                        : Read(row.Cells["سعر اللتر"].Value, out price);
                    long id = QuickEntryPumpWorkers.ReadId(row.Cells["materialID"].Value);
                    if (!totals.TryGetValue(id, out var sum)) totals[id] = sum = new Amounts();
                    try
                    {
                        Read(row.Cells["فارق القراءة"].Value, out decimal quantity);
                        Read(row.Cells["القيمة"].Value, out decimal value);
                        if (readingEdited || priceEdited)
                        {
                            Read(row.Cells["القراءة السابقة"].Value, out decimal previous);
                            Read(row.Cells["amanat"].Value, out decimal deposit);
                            quantity = current - previous - deposit;
                            value = quantity * price;
                        }
                        sum.Quantity += quantity;
                        sum.Value += value;
                        if (hasPrice)
                        {
                            sum.Prices += price;
                            sum.PricedRows++;
                        }
                    }
                    catch (OverflowException)
                    {
                        sum.OutsideRange = true;
                    }
                }
            }

            foreach (var card in cards)
            {
                totals.TryGetValue(card.Id, out var total);
                card.Show(total);
            }
        }

        private sealed class Amounts
        {
            public decimal Quantity, Value, Prices;
            public int PricedRows;
            public bool OutsideRange;
        }

        private sealed class MaterialCard : INotifyPropertyChanged
        {
            internal long Id { get; }
            public string Name { get; }
            public string QuantityText { get; private set; } = "0";
            public string PriceText { get; private set; } = "0";
            public string ValueText { get; private set; } = "0";
            public event PropertyChangedEventHandler PropertyChanged;

            internal MaterialCard(long id, string name)
            {
                Id = id;
                Name = name;
            }

            internal void Show(Amounts total)
            {
                string quantity = DisplayNumbers.Format(total?.Quantity ?? 0);
                string price = DisplayNumbers.Format(total != null && total.PricedRows > 0 ? total.Prices / total.PricedRows : 0);
                string value = DisplayNumbers.Format(total?.Value ?? 0);
                if (total?.OutsideRange == true) quantity = price = value = "—";
                if (quantity == QuantityText && price == PriceText && value == ValueText) return;

                QuantityText = quantity;
                PriceText = price;
                ValueText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
            }
        }
    }
}

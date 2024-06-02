using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayer {
    public static class DataGridExtensions {
        public static void RenameHeaders(this DataGrid dataGrid, Dictionary<string, string> headerNames) {
            foreach (var name in headerNames) {
                var column = dataGrid.Columns.FirstOrDefault(c => c.Header.ToString() == name.Key);
                if (column != null) {
                    column.Header = name.Value;
                }
            }
        }

        public static void HideHeaders(this DataGrid dataGrid, List<string> headersToHide) {
            foreach (var header in headersToHide) {
                var column = dataGrid.Columns.FirstOrDefault(c => c.Header.ToString() == header);
                if (column != null) {
                    column.Visibility = Visibility.Hidden;
                }
            }
        }

        public static void ChangeHeaderIndexes(this DataGrid dataGrid, Dictionary<string, int> headerIndexes) {

            foreach (var index in headerIndexes) {
                var column = dataGrid.Columns.FirstOrDefault(c => c.Header.ToString() == index.Key);
                if (column != null) {
                    column.DisplayIndex = index.Value;
                }
            }
        }
        public static void SetStandardDateFormat(this DataGrid dataGrid, string headerName) {
            var column = dataGrid.Columns.SingleOrDefault(c => c.Header.ToString() == headerName) as DataGridTextColumn;
            if (column != null) {
                var binding = column.Binding as System.Windows.Data.Binding;
                binding.StringFormat = "dd.MM.yyyy";
            }
        }
        public static void SetStandardDateTimeFormat(this DataGrid dataGrid, string headerName) {
            var column = dataGrid.Columns.SingleOrDefault(c => c.Header.ToString() == headerName) as DataGridTextColumn;
            if (column != null) {
                var binding = column.Binding as System.Windows.Data.Binding;
                binding.StringFormat = "HH:mm:ss dd.MM.yyyy";
            }
        }

    }
}
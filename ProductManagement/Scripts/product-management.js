(function ($, window, document, undefined) {
    'use strict';

    const ProductManagement = {
        config: {
            urls: {
                getProduct: '/Product/GetProduct',
                updateProduct: '/Product/UpdateProduct'
            },
            selectors: {
                editButton: '.edit-product',
                updateForm: '#updateProductForm',
                alertMessage: '#alertMessage'
            }
        },

        init: function () {
            this.bindEvents();
        },

        bindEvents: function () {
            const self = this;

            $(document).on('click', this.config.selectors.editButton, function (e) {
                const productId = $(this).data('id');
                self.loadProductData(productId);
            });

            $(this.config.selectors.updateForm).on('submit', function (e) {
                e.preventDefault();
                self.updateProduct();
            });
        },

        loadProductData: function (productId) {
            const self = this;

            $.ajax({
                url: this.config.urls.getProduct,
                type: 'GET',
                data: { id: productId },
                dataType: 'json',
                success: function (response) {
                    if (response.Success) {
                        self.populateForm(response.Data);
                        self.showAlert('Ürün bilgileri yüklendi', 'success');
                    } else {
                        self.showAlert(response.Message, 'danger');
                    }
                },
                error: function (xhr, status, error) {
                    self.showAlert('Ürün yüklenirken hata oluştu: ' + error, 'danger');
                }
            });
        },

        populateForm: function (product) {
            $('#ProductID').val(product.ProductID);
            $('#ProductName').val(product.ProductName);
            $('#CategoryID').val(product.CategoryID);
            $('#SupplierID').val(product.SupplierID);
            $('#UnitPrice').val(product.UnitPrice);
            $('#UnitsInStock').val(product.UnitsInStock);
            $('#QuantityPerUnit').val(product.QuantityPerUnit || '');
        },

        updateProduct: function () {
            const self = this;
            const formData = $(this.config.selectors.updateForm).serialize();

            $.ajax({
                url: this.config.urls.updateProduct,
                type: 'POST',
                data: formData,
                dataType: 'json',
                beforeSend: function () {
                    $('button[type="submit"]').prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> Güncelleniyor...');
                },
                success: function (response) {
                    if (response.Success) {
                        self.showAlert(response.Message, 'success');
                        self.updateProductTable(response.Data);
                        self.resetForm();
                        $('html, body').animate({ scrollTop: 0 }, 'slow');
                    } else {
                        self.showAlert(response.Message, 'danger');
                    }
                },
                error: function (xhr, status, error) {
                    self.showAlert('Güncelleme sırasında hata: ' + error, 'danger');
                },
                complete: function () {
                    $('button[type="submit"]').prop('disabled', false).html('<i class="fas fa-save"></i> Güncelle');
                }
            });
        },

        updateProductTable: function (products) {
            const tableBody = $('#productTable tbody');
            tableBody.empty();

            $.each(products, function (i, product) {
                const row = `
                    <tr data-product-id="${product.ProductID}">
                        <td>${product.ProductID}</td>
                        <td>${self.escapeHtml(product.ProductName)}</td>
                        <td>${self.escapeHtml(product.CategoryName || '-')}</td>
                        <td>${self.escapeHtml(product.SupplierName || '-')}</td>
                        <td>${self.escapeHtml(product.QuantityPerUnit || '-')}</td>
                        <td>${self.formatPrice(product.UnitPrice)}</td>
                        <td>${product.UnitsInStock}</td>
                        <td>
                            <button class="btn btn-sm btn-info edit-product" data-id="${product.ProductID}">
                                <i class="fas fa-edit"></i> Düzenle
                            </button>
                        </td>
                    </tr>
                `;
                tableBody.append(row);
            });
        },

        resetForm: function () {
            $('#updateProductForm')[0].reset();
            $('#ProductID').val('');
        },

        showAlert: function (message, type) {
            const alertDiv = $(this.config.selectors.alertMessage);
            alertDiv.removeClass('alert-success alert-danger alert-warning alert-info')
                .addClass(`alert-${type}`)
                .html(`<i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-triangle'}"></i> ${message}`)
                .fadeIn();

            setTimeout(() => {
                alertDiv.fadeOut();
            }, 5000);
        },

        formatPrice: function (price) {
            if (!price) return '₺0,00';
            return new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' }).format(price);
        },

        escapeHtml: function (text) {
            if (!text) return '';
            const map = {
                '&': '&amp;',
                '<': '&lt;',
                '>': '&gt;',
                '"': '&quot;',
                "'": '&#39;'
            };
            return text.replace(/[&<>"']/g, function (m) { return map[m]; });
        }
    };

    $(document).ready(function () {
        ProductManagement.init();
    });

})(jQuery, window, document);
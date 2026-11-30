// Validación del lado del cliente con formato numérico es-EC (coma decimal, punto de miles).
// Se carga después de jQuery Validate; sin esto rechazaría valores como "32,38".
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    // "1.234,56" -> 1234.56
    function parseNumber(value) {
        return parseFloat(String(value).replace(/\./g, "").replace(",", "."));
    }

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/.test(value);
    };

    $.validator.methods.range = function (value, element, param) {
        var number = parseNumber(value);
        return this.optional(element) || (number >= param[0] && number <= param[1]);
    };

    $.validator.methods.min = function (value, element, param) {
        return this.optional(element) || parseNumber(value) >= param;
    };

    $.validator.methods.max = function (value, element, param) {
        return this.optional(element) || parseNumber(value) <= param;
    };
})(window.jQuery);

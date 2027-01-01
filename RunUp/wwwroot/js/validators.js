(function ($) {
    function parseLocal(value) {
        var p = value.split(/[-T:]/).map(Number);
        return new Date(p[0], p[1] - 1, p[2], p[3] || 0, p[4] || 0);
    }

    $.validator.addMethod("futuredate", function (value, element) {
        return this.optional(element) || parseLocal(value) >= new Date();
    });
    $.validator.unobtrusive.adapters.addBool("futuredate");

    $.validator.addMethod("minimumage", function (value, element, years) {
        if (this.optional(element)) return true;
        var birth = parseLocal(value);
        var limit = new Date();
        limit.setHours(0, 0, 0, 0);
        limit.setFullYear(limit.getFullYear() - years);
        return birth <= limit;
    });
    $.validator.unobtrusive.adapters.addSingleVal("minimumage", "years");
})(jQuery);

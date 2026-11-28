-- Mail read reporting is server-only bookkeeping.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "mail_report_silent",
    marker = "__openkleins_mail_report_silent",
    apply = function(self)
        local mail = self:require("logic/mail_ui/logic_mail", "logic_mail")
        if type(mail) ~= "table" then
            return "not ready"
        end

        mail.SendMailReportReq = function()
        end

        return "applied"
    end
})


# SPDX-License-Identifier: GPL-3.0-only
# Read only the Git index. Never print file contents or matched credential values.
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $paths=@(git -c core.quotepath=false ls-files)
    if($LASTEXITCODE -or !$paths.Count){throw 'A local Git checkout with staged source is required'}
    $required=@('LICENSE','THIRD_PARTY_NOTICES.md','NOTICE.md','PRIVACY.md','BUILD.md','README.md','README.en.md',
                'DISTRIBUTION.md','guide/resources.cjs','guide/quick.cjs','scripts/package.ps1','scripts/build-msi.py','global.json','RemoteBuddy.sln')
    $issues=@()
    foreach($f in $required){if($paths -cnotcontains $f){$issues+="Missing required file $f"}}
    foreach($p in $paths){
        if($p -match '(^|/)(\.env[^/]*|\.ssh|\.aws|\.vs|\.idea|bin|obj|dist|backup|node_modules|logs?|TestResults|\.github/workflows)(/|$)|\.(pfx|p12|pem|key|cer|dmp|exe|msi|dll|zip|lnk|log|trx|sqlite|db|user|bak|tar|gz)$|(^|/)(config|desktop|pointer|common-phrases)\.json$'){
            $issues+="Private, generated or deployment file $p"
        }
    }
    $rules=@('-----BEGIN ([A-Z0-9 ]+ )?PRIVATE KEY-----','(gh[pousr]_[0-9A-Za-z]{36,}|github_pat_[A-Za-z0-9_]{30,}|sk-proj-[A-Za-z0-9_-]{25,})',
        '(AKIA|ASIA)[A-Z0-9]{16}','[A-Za-z]:[\\/]Users[\\/][^\\/]+[\\/](AppData|Desktop|Documents)[\\/]')
    foreach($pattern in $rules){
        $hits=@(git grep --cached -I -l -E -e $pattern -- . ':(exclude)scripts/check-source.ps1')
        if($LASTEXITCODE -gt 1){throw 'git grep failed'}
        foreach($hit in $hits){
            if($pattern -eq $rules[-1] -and $hit -like 'src/RemoteBuddy.Tests/*.cs'){
                $fixturePaths=@(git grep --cached -I -h -o -E -e $pattern -- $hit)
                if($fixturePaths.Count -gt 0 -and !($fixturePaths|Where-Object {$_ -cnotmatch '^C:\\Users\\(Alice Smith|alice|PrivateAccount|tester|User)\\(AppData|Desktop)\\$'})){continue}
            }
            $issues+="Review sensitive pattern in $hit"
        }
    }
    if($issues.Count){$issues|Sort-Object -Unique;throw 'Resolve source findings before making an archive'}
    "PASS $($paths.Count) tracked files. Review binary assets and Git history separately."
} finally {Pop-Location}

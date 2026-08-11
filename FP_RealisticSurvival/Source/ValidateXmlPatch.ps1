param(
    [Parameter(Mandatory = $true)]
    [string]$BasePath,

    [Parameter(Mandatory = $true)]
    [string[]]$PatchPaths
)

$document = New-Object System.Xml.XmlDocument
$document.PreserveWhitespace = $true
$document.Load((Resolve-Path -LiteralPath $BasePath))
$failures = New-Object System.Collections.Generic.List[string]

foreach ($patchPath in $PatchPaths) {
    $patch = New-Object System.Xml.XmlDocument
    $patch.PreserveWhitespace = $true
    $patch.Load((Resolve-Path -LiteralPath $patchPath))

    foreach ($operation in $patch.DocumentElement.ChildNodes) {
        if ($operation.NodeType -ne [System.Xml.XmlNodeType]::Element) {
            continue
        }

        $xpath = $operation.GetAttribute('xpath')
        $targets = @($document.SelectNodes($xpath))
        if ($targets.Count -eq 0) {
            $failures.Add("$patchPath :: $($operation.LocalName) :: $xpath")
            continue
        }

        switch ($operation.LocalName) {
            'remove' {
                foreach ($target in $targets) {
                    [void]$target.ParentNode.RemoveChild($target)
                }
            }
            'setattribute' {
                $name = $operation.GetAttribute('name')
                foreach ($target in $targets) {
                    $target.SetAttribute($name, $operation.InnerText)
                }
            }
            'set' {
                foreach ($target in $targets) {
                    $target.InnerText = $operation.InnerText
                }
            }
            'append' {
                foreach ($target in $targets) {
                    foreach ($child in $operation.ChildNodes) {
                        if ($child.NodeType -eq [System.Xml.XmlNodeType]::Element) {
                            [void]$target.AppendChild($document.ImportNode($child, $true))
                        }
                    }
                }
            }
        }
    }
}

if ($failures.Count -gt 0) {
    $failures | ForEach-Object { Write-Error $_ }
    exit 1
}

Write-Output "Validated $($PatchPaths.Count) patch file(s) against $BasePath"

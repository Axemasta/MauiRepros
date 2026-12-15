# Prism Android Back Button Repro

> This reproduction utilizes the very latest prism builds only available for commercial license holders. If you are a commercial license holder, please ensure you have your nuget credentials configured on your local machine in order to restore the prism packages. If you are not a commercial license holder, in order to run this repro you will need to downgrade to a publicly available prism version (9.0.537) and remove the package mappings in the nuget.config. 

This is a reproduction app demonstrating how repeated spamming of the hardware back button can cause Prism navigation events to get chained and start throwing exceptions.


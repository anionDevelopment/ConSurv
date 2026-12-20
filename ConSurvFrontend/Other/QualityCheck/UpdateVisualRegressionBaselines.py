import os
import sys
from ScriptCollection.TFCPS.NodeJS.TFCPS_CodeUnitSpecific_NodeJS import TFCPS_CodeUnitSpecific_NodeJS_Functions,TFCPS_CodeUnitSpecific_NodeJS_CLI
from ScriptCollection.TFCPS.TFCPS_VisualRegressionTests import TFCPS_VisualRegressionTests

# CommonTasks.py is located in the parent-folder of this script.
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from CommonTasks import generate_not_committed_files_of_application  # pylint: disable=wrong-import-position


def update_visual_regression_baselines():
    tf:TFCPS_CodeUnitSpecific_NodeJS_Functions=TFCPS_CodeUnitSpecific_NodeJS_CLI.parse(__file__)
    # The visual-regression-tests start the application from its source-code, which can only be compiled if the files
    # which are not committed exist. This script has to work without building the codeunits before (for example in a
    # fresh clone), so it generates these files itself.
    generate_not_committed_files_of_application(tf)
    TFCPS_VisualRegressionTests(tf).run(True)



if __name__ == "__main__":
    update_visual_regression_baselines()

// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

< !--Light Mode Toggle-- >
<label>
    <input type="checkbox" id="modeToggle"> Light Mode
</label>

<!--Print Button-- >
<button onclick="printResume()">Print Resume</button>

<script>
    // Light Mode Toggle
    document.getElementById('modeToggle').addEventListener('change', function () {
        document.body.classList.toggle('light-mode', this.checked);
    });

function printResume() {
    var originalContents = document.body.innerHTML;
    var cvContents = document.querySelector(".container").outerHTML;

    document.body.innerHTML = "<div style='border: 2px solid black; padding: 10px;'>" + cvContents + "</div>"; // Keep border
    window.print();
    document.body.innerHTML = originalContents; // Restore page
}

</script>

/*code assested by chatGPT and codeium*/
const xlsx = require('xlsx');
const mammoth = require('mammoth');
const fs = require('fs');
const path = require('path');

const excelPath = path.join(__dirname, '..', 'Copy of UserStories_RSPL_GradebookTracker (002).xlsx');
const docxPath = path.join(__dirname, '..', 'SOW_RSPL_GradebookTracker (002).docx');

// Read Excel
try {
    const workbook = xlsx.readFile(excelPath);
    let excelText = '';
    workbook.SheetNames.forEach(sheetName => {
        excelText += `=== Sheet: ${sheetName} ===\n`;
        const worksheet = workbook.Sheets[sheetName];
        excelText += xlsx.utils.sheet_to_csv(worksheet);
        excelText += '\n\n';
    });
    fs.writeFileSync('excel_output.txt', excelText);
    console.log('Excel extraction complete.');
} catch (e) {
    console.error('Error reading Excel:', e);
}

// Read Word
mammoth.extractRawText({path: docxPath})
    .then(function(result) {
        fs.writeFileSync('word_output.txt', result.value);
        console.log('Word extraction complete.');
    })
    .catch(function(err) {
        console.error('Error reading Word:', err);
    });
